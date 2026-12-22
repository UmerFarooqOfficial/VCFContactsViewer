namespace VcfContactsViewer.Tests
{
    public class ContactTests
    {
        [Theory]
        [InlineData("Ali Raza", "A")]
        [InlineData("ali raza", "A")]
        [InlineData("Émile Dupont", "E")]
        [InlineData("24 Hour Example Coffee", "#")]
        [InlineData("احمد خان", "ا")]
        [InlineData("", "#")]
        public void GroupKey_IsFirstLetter_OrHash(string fullName, string expected)
        {
            Contact contact = new() { FullName = fullName };

            Assert.Equal(expected, contact.GroupKey);
        }

        [Fact]
        public void DisplayName_UsesPhone_ThenEmail_ThenNoNameText()
        {
            Contact withPhone = new() { Phones = { "+1 202-555-0130" }, Emails = { "a@example.com" } };
            Contact withEmail = new() { Emails = { "a@example.com" } };
            Contact empty = new();

            Assert.Equal("+1 202-555-0130", withPhone.DisplayName);
            Assert.Equal("a@example.com", withEmail.DisplayName);
            Assert.Equal(Contact.NoNameText, empty.DisplayName);
        }
    }
}
