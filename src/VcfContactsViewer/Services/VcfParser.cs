using System.Text.RegularExpressions;

namespace VcfContactsViewer.Services
{
    /// <summary>
    /// Parses VCF (vCard) files, versions 2.1, 3.0 and 4.0, into contact models.
    /// </summary>
    public static class VcfParser
    {
        // Matches 1990-05-15, 19900515, --0515 and --05-15, with an optional time after the date.
        private static readonly Regex DatePattern = new(
            @"^(?:([0-9]{4})-?|--)([0-9]{2})-?([0-9]{2})(?:[T\s].*)?$",
            RegexOptions.Compiled);

        /// <summary>
        /// Reads a VCF file and returns its contacts.
        /// </summary>
        /// <param name="filePath">The full path of the VCF file to parse.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="filePath"/> is null or empty.</exception>
        /// <exception cref="FileNotFoundException">Thrown when the file does not exist.</exception>
        /// <exception cref="IOException">Thrown when the file cannot be read.</exception>
        public static List<Contact> Parse(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentNullException(nameof(filePath), "File path cannot be null or empty.");

            if (!File.Exists(filePath))
                throw new FileNotFoundException("VCF file not found.", filePath);

            return ParseLines(File.ReadLines(filePath, Encoding.UTF8));
        }

        /// <summary>
        /// Reads contacts from vCard text instead of a file.
        /// </summary>
        public static List<Contact> ParseText(string content) =>
            ParseLines(content.Split(["\r\n", "\n", "\r"], StringSplitOptions.None));

        private static List<Contact> ParseLines(IEnumerable<string> rawLines)
        {
            var contacts = new List<Contact>();
            Contact? contact = null;
            string nameFromParts = string.Empty;
            bool isVersion21 = false;

            foreach (string line in ReadUnfoldedLines(rawLines))
            {
                if (!TrySplitLine(line, out string field, out string parameters, out string value))
                    continue;

                if (field == "BEGIN" && value.Equals("VCARD", StringComparison.OrdinalIgnoreCase))
                {
                    contact = new Contact();
                    nameFromParts = string.Empty;
                    isVersion21 = false;
                    continue;
                }

                if (contact == null)
                    continue;

                if (IsQuotedPrintable(parameters))
                    value = DecodeQuotedPrintable(value);

                switch (field)
                {
                    case "VERSION":
                        isVersion21 = value == "2.1";
                        break;
                    case "FN":
                        contact.FullName = Unescape(value, isVersion21);
                        break;
                    case "N":
                        nameFromParts = BuildName(SplitParts(value, isVersion21));
                        break;
                    case "TEL":
                        AddPhone(contact.Phones, RemovePrefix(Unescape(value, isVersion21), "tel:"));
                        break;
                    case "EMAIL":
                        AddIfPresent(contact.Emails, RemovePrefix(Unescape(value, isVersion21), "mailto:"));
                        break;
                    case "ORG":
                        List<string> org = SplitParts(value, isVersion21);
                        contact.Company = org[0];
                        contact.Department = string.Join(", ", org.Skip(1).Where(p => p.Length > 0));
                        break;
                    case "BDAY":
                        contact.Birthday = FormatDate(Unescape(value, isVersion21));
                        break;
                    case "URL":
                        AddIfPresent(contact.Websites, Unescape(value, isVersion21));
                        break;
                    case "NOTE":
                        AddIfPresent(contact.Notes, Unescape(value, isVersion21));
                        break;
                    case "NICKNAME":
                        contact.Nickname = string.Join(", ", SplitParts(value, isVersion21, ',').Where(p => p.Length > 0));
                        break;
                    case "TITLE":
                        contact.JobTitle = Unescape(value, isVersion21);
                        break;
                    case "ROLE":
                        contact.Role = Unescape(value, isVersion21);
                        break;
                    case "ADR":
                        AddIfPresent(contact.Addresses, FormatAddress(SplitParts(value, isVersion21)));
                        break;
                    case "ANNIVERSARY":
                    case "X-ANNIVERSARY":
                        contact.Anniversary = FormatDate(Unescape(value, isVersion21));
                        break;
                    case "IMPP":
                        AddIfPresent(contact.Messaging, Unescape(value, isVersion21));
                        break;
                    case "X-SOCIALPROFILE":
                        AddIfPresent(contact.SocialProfiles, Unescape(value, isVersion21));
                        break;
                    case "RELATED":
                    case "X-ABRELATEDNAMES":
                        string related = Unescape(value, isVersion21);
                        // Version 4.0 may link to another contact by ID, which means nothing to a person.
                        if (!related.StartsWith("urn:", StringComparison.OrdinalIgnoreCase))
                            AddIfPresent(contact.RelatedPeople, related);
                        break;
                    case "CATEGORIES":
                        contact.Groups.AddRange(SplitParts(value, isVersion21, ',').Where(p => p.Length > 0));
                        break;
                    case "END":
                        if (contact.FullName.Length == 0)
                            contact.FullName = nameFromParts.Length > 0 ? nameFromParts : contact.Company;

                        contact.IsBusiness = nameFromParts.Length == 0
                            && contact.Company.Length > 0
                            && contact.FullName == contact.Company;

                        contacts.Add(contact);
                        contact = null;
                        break;
                }
            }

            return contacts;
        }

        /// <summary>
        /// Joins long values that the file splits over several lines.
        /// </summary>
        private static IEnumerable<string> ReadUnfoldedLines(IEnumerable<string> rawLines)
        {
            var current = new StringBuilder();
            bool isQuotedPrintable = false;

            foreach (string rawLine in rawLines)
            {
                // Version 2.1 ends a line with "=" when the value continues on the next line.
                if (isQuotedPrintable && current.Length > 0 && current[^1] == '=')
                {
                    current.Length--;
                    current.Append(rawLine);
                    continue;
                }

                // Versions 3.0 and 4.0 start a continued line with one space or tab.
                if (current.Length > 0 && rawLine.Length > 0 && (rawLine[0] == ' ' || rawLine[0] == '\t'))
                {
                    current.Append(rawLine, 1, rawLine.Length - 1);
                    continue;
                }

                if (current.Length > 0)
                    yield return current.ToString();

                current.Clear();
                current.Append(rawLine);

                int colon = rawLine.IndexOf(':');
                isQuotedPrintable = colon > 0 && IsQuotedPrintable(rawLine[..colon]);
            }

            if (current.Length > 0)
                yield return current.ToString();
        }

        /// <summary>
        /// Splits a line such as "item1.TEL;TYPE=CELL:555-0101" into field, parameters and value.
        /// </summary>
        private static bool TrySplitLine(string line, out string field, out string parameters, out string value)
        {
            field = parameters = value = string.Empty;

            // A colon inside quotes belongs to a parameter, not to the value.
            int colon = -1;
            bool insideQuotes = false;
            for (int i = 0; i < line.Length; i++)
            {
                if (line[i] == '"')
                {
                    insideQuotes = !insideQuotes;
                }
                else if (line[i] == ':' && !insideQuotes)
                {
                    colon = i;
                    break;
                }
            }

            if (colon <= 0)
                return false;

            string header = line[..colon];
            value = line[(colon + 1)..].Trim();

            int semicolon = header.IndexOf(';');
            field = semicolon < 0 ? header : header[..semicolon];
            parameters = semicolon < 0 ? string.Empty : header[(semicolon + 1)..];

            // Apple adds a group name before the field, such as "item1.URL".
            field = field[(field.LastIndexOf('.') + 1)..].Trim().ToUpperInvariant();
            return true;
        }

        private static bool IsQuotedPrintable(string parameters) =>
            parameters.Contains("QUOTED-PRINTABLE", StringComparison.OrdinalIgnoreCase);

        /// <summary>
        /// Decodes version 2.1 text, where "=C3=BC" means "ü".
        /// </summary>
        private static string DecodeQuotedPrintable(string value)
        {
            byte[] source = Encoding.UTF8.GetBytes(value);
            var result = new List<byte>(source.Length);

            for (int i = 0; i < source.Length; i++)
            {
                if (source[i] == '=' && i + 2 < source.Length
                    && char.IsAsciiHexDigit((char)source[i + 1])
                    && char.IsAsciiHexDigit((char)source[i + 2]))
                {
                    result.Add(Convert.ToByte($"{(char)source[i + 1]}{(char)source[i + 2]}", 16));
                    i += 2;
                }
                else
                {
                    result.Add(source[i]);
                }
            }

            return Encoding.UTF8.GetString(result.ToArray());
        }

        /// <summary>
        /// Turns escaped text such as "\n" and "\," into a line break and a comma.
        /// </summary>
        private static string Unescape(string value, bool isVersion21)
        {
            var result = new StringBuilder(value.Length);

            for (int i = 0; i < value.Length; i++)
            {
                char next = value[i] == '\\' && i + 1 < value.Length ? value[i + 1] : '\0';

                if (next == ';')
                {
                    result.Append(next);
                    i++;
                }
                else if (!isVersion21 && (next == 'n' || next == 'N'))
                {
                    result.Append('\n');
                    i++;
                }
                else if (!isVersion21 && (next == ',' || next == ':' || next == '\\'))
                {
                    result.Append(next);
                    i++;
                }
                else
                {
                    result.Append(value[i]);
                }
            }

            return result.ToString().Trim();
        }

        /// <summary>
        /// Splits a value on ";" but keeps an escaped "\;" as text.
        /// </summary>
        private static List<string> SplitParts(string value, bool isVersion21, char separator = ';')
        {
            var parts = new List<string>();
            int start = 0;

            for (int i = 0; i < value.Length; i++)
            {
                if (value[i] == '\\')
                {
                    i++;
                }
                else if (value[i] == separator)
                {
                    parts.Add(Unescape(value[start..i], isVersion21));
                    start = i + 1;
                }
            }

            parts.Add(Unescape(value[start..], isVersion21));
            return parts;
        }

        /// <summary>
        /// Builds a display name. The file order is family, given, middle, prefix, suffix.
        /// </summary>
        private static string BuildName(List<string> parts)
        {
            int[] displayOrder = [3, 1, 2, 0, 4];

            return string.Join(" ", displayOrder
                .Where(i => i < parts.Count && parts[i].Length > 0)
                .Select(i => parts[i]));
        }

        /// <summary>
        /// Formats an address. The file order is PO box, extended, street, city, region, postal code, country.
        /// </summary>
        private static string FormatAddress(List<string> parts)
        {
            string Part(int i) => i < parts.Count ? parts[i] : string.Empty;

            string cityAndRegion = string.Join(", ", new[] { Part(3), Part(4) }.Where(p => p.Length > 0));
            string cityLine = string.Join(" ", new[] { cityAndRegion, Part(5) }.Where(p => p.Length > 0));
            string[] lines = [Part(0), Part(1), Part(2), cityLine, Part(6)];

            return string.Join("\n", lines.Where(l => l.Length > 0));
        }


        /// <summary>
        /// Formats a birthday as "15 May 1990". Text that is not a full date is returned unchanged.
        /// </summary>
        private static string FormatDate(string value)
        {
            Match match = DatePattern.Match(value);
            if (!match.Success)
                return value;

            // Apple saves the year 1604 when the year is unknown.
            string year = match.Groups[1].Value;
            bool hasYear = year.Length > 0 && year != "1604";

            // 2000 is a leap year, so 29 February stays valid when there is no year.
            string date = $"{(hasYear ? year : "2000")}{match.Groups[2].Value}{match.Groups[3].Value}";

            if (!DateTime.TryParseExact(date, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime birthday))
                return value;

            return birthday.ToString(hasYear ? "d MMMM yyyy" : "d MMMM", CultureInfo.InvariantCulture);
        }

        private static string RemovePrefix(string value, string prefix) =>
            value.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) ? value[prefix.Length..] : value;

        /// <summary>
        /// Adds a phone number unless the contact already has it, even with different spaces or dashes.
        /// </summary>
        private static void AddPhone(List<string> phones, string phone)
        {
            string key = GetPhoneKey(phone);

            if (!phones.Any(p => GetPhoneKey(p) == key))
                AddIfPresent(phones, phone);
        }

        /// <summary>
        /// Removes spaces, dashes and brackets, and treats a leading "00" as "+".
        /// </summary>
        private static string GetPhoneKey(string phone)
        {
            string key = string.Concat(phone.Where(ch => char.IsLetterOrDigit(ch) || "+*#,;".Contains(ch)));
            return key.StartsWith("00", StringComparison.Ordinal) ? "+" + key[2..] : key;
        }
        private static void AddIfPresent(List<string> values, string value)
        {
            if (value.Length > 0)
                values.Add(value);
        }
    }
}
