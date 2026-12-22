namespace VcfContactsViewer.Models
{
    public class Contact
    {
        public string FullName { get; set; } = string.Empty;
        public List<string> Phones { get; } = [];
        public List<string> Emails { get; } = [];
        public string Company { get; set; } = string.Empty;
        /// <summary>
        /// True for a business with no person's name. Its name is the company name.
        /// </summary>
        public bool IsBusiness { get; set; }
        public string Nickname { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string JobTitle { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public List<string> Addresses { get; } = [];
        public string Anniversary { get; set; } = string.Empty;
        public List<string> Messaging { get; } = [];
        public List<string> SocialProfiles { get; } = [];
        public List<string> RelatedPeople { get; } = [];
        public List<string> Groups { get; } = [];
        public string Birthday { get; set; } = string.Empty;
        public List<string> Websites { get; } = [];
        public List<string> Notes { get; } = [];

        public const string NoNameText = "(No name)";

        /// <summary>
        /// The text shown in the contact list. It is never empty.
        /// </summary>
        public string DisplayName => FullName.Length > 0
            ? FullName
            : Phones.Concat(Emails).FirstOrDefault() ?? NoNameText;

        /// <summary>
        /// The letter group in the contact list. Names that do not start with a letter, and contacts with no name, use "#".
        /// </summary>
        public string GroupKey
        {
            get
            {
                if (FullName.Length == 0)
                    return "#";

                // Splits "É" into "E" plus its accent, so accented names join their base letter.
                char first = FullName.Normalize(NormalizationForm.FormD)[0];
                return char.IsLetter(first) ? char.ToUpperInvariant(first).ToString() : "#";
            }
        }
    }
}
