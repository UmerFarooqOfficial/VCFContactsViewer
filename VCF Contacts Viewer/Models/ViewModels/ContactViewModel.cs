namespace VCF_Contacts_Viewer.Models.ViewModels
{
    public class ContactViewModel
    {
        public string FullName { get; set; } = string.Empty;
        public List<string> Phones { get; } = [];
        public List<string> Emails { get; } = [];
        public string Company { get; set; } = string.Empty;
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