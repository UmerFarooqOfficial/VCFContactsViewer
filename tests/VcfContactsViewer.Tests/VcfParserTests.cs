namespace VcfContactsViewer.Tests
{
    public class VcfParserTests
    {
        /// <summary>
        /// Wraps the lines in one version 3.0 card and returns its contact.
        /// </summary>
        private static Contact ParseCard(params string[] lines) => ParseVersion("3.0", lines);

        /// <summary>
        /// Wraps the lines in one version 2.1 card and returns its contact.
        /// </summary>
        private static Contact ParseCard21(params string[] lines) => ParseVersion("2.1", lines);

        private static Contact ParseVersion(string version, string[] lines)
        {
            string[] all = ["BEGIN:VCARD", $"VERSION:{version}", .. lines, "END:VCARD"];
            return Assert.Single(VcfParser.ParseText(string.Join("\r\n", all)));
        }

        [Fact]
        public void SampleFile_HasTwentyContacts_AllWithAName()
        {
            string path = Path.Combine(AppContext.BaseDirectory, "TestData", "sample-contacts.vcf");

            List<Contact> contacts = VcfParser.Parse(path);

            Assert.Equal(20, contacts.Count);
            Assert.All(contacts, c => Assert.NotEmpty(c.DisplayName));
        }

        [Fact]
        public void ParseText_ReadsEveryCard_AndIgnoresTextOutsideCards()
        {
            string text = "Header text\r\nBEGIN:VCARD\r\nFN:One\r\nEND:VCARD\r\nBEGIN:VCARD\r\nFN:Two\r\nEND:VCARD\r\n";

            List<Contact> contacts = VcfParser.ParseText(text);

            Assert.Equal(new[] { "One", "Two" }, contacts.Select(c => c.FullName));
        }

        [Fact]
        public void ParseText_EmptyText_ReturnsNoContacts()
        {
            Assert.Empty(VcfParser.ParseText(string.Empty));
        }

        [Fact]
        public void Phones_KeepsEveryNumber_InFileOrder()
        {
            Contact c = ParseCard("FN:Ali Raza", "TEL;TYPE=CELL:+1 202-555-0103", "TEL;TYPE=WORK:+1 202-555-0104");

            Assert.Equal(new[] { "+1 202-555-0103", "+1 202-555-0104" }, c.Phones);
        }

        [Fact]
        public void Phones_HidesRepeatedNumbers_WrittenDifferently()
        {
            Contact c = ParseCard(
                "FN:Ali Raza",
                "TEL:+1 202-555-0103",
                "TEL:+1 (202) 555-0103",
                "TEL:0044 20 7946 0109",
                "TEL:+44 20 7946 0109");

            Assert.Equal(new[] { "+1 202-555-0103", "0044 20 7946 0109" }, c.Phones);
        }

        [Fact]
        public void Phones_RemovesTelPrefix_AndReadsQuotedParameters()
        {
            Contact c = ParseCard("FN:Omar Malik", "TEL;VALUE=uri;TYPE=\"voice,cell\":tel:+1-202-555-0107");

            Assert.Equal("+1-202-555-0107", Assert.Single(c.Phones));
        }

        [Fact]
        public void FieldNames_IgnoreCase_AndApplePrefixes()
        {
            Contact c = ParseCard(
                "fn:Noah Johnson",
                "item1.TEL;type=pref:+1 202-555-0110",
                "item1.X-ABLabel:Main",
                "item2.email:noah@example.com");

            Assert.Equal("Noah Johnson", c.FullName);
            Assert.Equal("+1 202-555-0110", Assert.Single(c.Phones));
            Assert.Equal("noah@example.com", Assert.Single(c.Emails));
        }

        [Fact]
        public void FoldedLines_AreJoined()
        {
            Contact c = ParseCard("FN:Fatima Ahmed", "NOTE:A long note that is", "  folded over two lines.");

            Assert.Equal("A long note that is folded over two lines.", Assert.Single(c.Notes));
        }

        [Fact]
        public void EscapedCharacters_AreDecoded()
        {
            Contact c = ParseCard("FN:Fatima Ahmed", @"NOTE:Line one\nComma\, semicolon\; path C:\\temp");

            Assert.Equal("Line one\nComma, semicolon; path C:\\temp", Assert.Single(c.Notes));
        }

        [Fact]
        public void Version21_QuotedPrintableText_IsDecoded()
        {
            Contact c = ParseCard21(
                "N;CHARSET=UTF-8;ENCODING=QUOTED-PRINTABLE:M=C3=BCller;J=C3=BCrgen;;;",
                "NOTE;CHARSET=UTF-8;ENCODING=QUOTED-PRINTABLE:Line one.=0D=0ACaf=",
                "=C3=A9");

            Assert.Equal("Jürgen Müller", c.FullName);
            Assert.Equal("Line one.\r\nCafé", Assert.Single(c.Notes));
        }

        [Fact]
        public void Name_IsBuiltFromNameParts_WhenFullNameIsMissing()
        {
            Contact c = ParseCard("N:Montgomery;Alexandria;Josephine;Dr.;PhD");

            Assert.Equal("Dr. Alexandria Josephine Montgomery PhD", c.FullName);
        }

        [Fact]
        public void Name_UsesCompany_WhenThereIsNoName()
        {
            Contact c = ParseCard("ORG:Example Coffee");

            Assert.Equal("Example Coffee", c.FullName);
            Assert.True(c.IsBusiness);
        }

        [Theory]
        [InlineData("N:;;;;", "Example Coffee", true)]
        [InlineData("N:;Test Bakery;;;", "Test Bakery", false)]
        public void IsBusiness_OnlyWhenThereIsNoPersonName(string nameLine, string name, bool expected)
        {
            Contact c = ParseCard(nameLine, "FN:" + name, "ORG:" + name);

            Assert.Equal(expected, c.IsBusiness);
        }

        [Fact]
        public void Organization_IsSplitIntoCompanyAndDepartment()
        {
            Contact c = ParseCard("FN:Ali Raza", "ORG:Example Solutions;Engineering;Mobile Team");

            Assert.Equal("Example Solutions", c.Company);
            Assert.Equal("Engineering, Mobile Team", c.Department);
        }

        [Theory]
        [InlineData("1990-05-15", "15 May 1990")]
        [InlineData("19851102", "2 November 1985")]
        [InlineData("--0822", "22 August")]
        [InlineData("1604-02-29", "29 February")]
        [InlineData("1978-12-03T00:00:00Z", "3 December 1978")]
        [InlineData("circa 1960", "circa 1960")]
        public void Birthday_IsFormatted(string value, string expected)
        {
            Contact c = ParseCard("FN:Test Person", "BDAY:" + value);

            Assert.Equal(expected, c.Birthday);
        }

        [Fact]
        public void Address_IsFormattedOnSeparateLines()
        {
            Contact c = ParseCard("FN:Omar Malik", "ADR;TYPE=home:;Apt 4B;200 Example Road;Springfield;EX;00000;Example Land");

            Assert.Equal("Apt 4B\n200 Example Road\nSpringfield, EX 00000\nExample Land", Assert.Single(c.Addresses));
        }

        [Fact]
        public void Related_SkipsLinksToOtherContacts()
        {
            Contact c = ParseCard(
                "FN:Omar Malik",
                "RELATED;VALUE=uri:urn:uuid:03a0e51f-d1aa-4385-8a53-e29025acd8af",
                "RELATED;VALUE=text:Sara Malik");

            Assert.Equal("Sara Malik", Assert.Single(c.RelatedPeople));
        }

        [Fact]
        public void Categories_AreSplitOnCommas_ButKeepEscapedCommas()
        {
            Contact c = ParseCard("FN:Omar Malik", @"CATEGORIES:Family,Old\, close friends");

            Assert.Equal(new[] { "Family", "Old, close friends" }, c.Groups);
        }

        [Fact]
        public void EmptyFields_AddNothing()
        {
            Contact c = ParseCard("FN:Youssef Haddad", "EMAIL:", "URL:", "NOTE:", "BDAY:", "ORG:");

            Assert.Empty(c.Emails);
            Assert.Empty(c.Websites);
            Assert.Empty(c.Notes);
            Assert.Empty(c.Birthday);
            Assert.Empty(c.Company);
        }
    }
}
