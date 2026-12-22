namespace VcfContactsViewer.Tests
{
    public class ContactSearchTests
    {
        private static readonly List<Contact> Contacts =
        [
            new() { FullName = "Sara Khan" },
            new() { FullName = "Jürgen Müller" },
            new() { FullName = "Ali Raza" },
            new() { Phones = { "+1 202-555-0130" } },
        ];

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public void Filter_EmptyQuery_ReturnsAll(string query)
        {
            Assert.Equal(Contacts.Count, ContactSearch.Filter(Contacts, query).Count);
        }

        [Fact]
        public void Filter_MatchesWordsInAnyOrder()
        {
            Contact match = Assert.Single(ContactSearch.Filter(Contacts, "khan sara"));

            Assert.Equal("Sara Khan", match.FullName);
        }

        [Fact]
        public void Filter_IgnoresCaseAndAccents()
        {
            Contact match = Assert.Single(ContactSearch.Filter(Contacts, "JURGEN"));

            Assert.Equal("Jürgen Müller", match.FullName);
        }

        [Fact]
        public void Filter_SearchesTheShownText_OfContactsWithNoName()
        {
            Contact match = Assert.Single(ContactSearch.Filter(Contacts, "555-0130"));

            Assert.Equal("+1 202-555-0130", match.DisplayName);
        }

        [Fact]
        public void Filter_NoMatch_ReturnsEmpty()
        {
            Assert.Empty(ContactSearch.Filter(Contacts, "zzz"));
        }
    }
}
