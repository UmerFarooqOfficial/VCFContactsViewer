namespace VCF_Contacts_Viewer.Models.ViewModels
{
    public class ContactViewModel
    {
        public string FullName { get; set; } = string.Empty;
        public List<string> Phones { get; } = [];
        public List<string> Emails { get; } = [];
        public string Company { get; set; } = string.Empty;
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

        /// <summary>
        /// The text shown in the contact list. It is never empty.
        /// </summary>
        public string DisplayName => FullName.Length > 0
            ? FullName
            : Phones.Concat(Emails).FirstOrDefault() ?? "(No name)";
    }
}