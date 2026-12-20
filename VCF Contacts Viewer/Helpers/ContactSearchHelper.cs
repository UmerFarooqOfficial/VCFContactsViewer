namespace VCF_Contacts_Viewer.Helpers
{
    /// <summary>
    /// Filters contacts by name.
    /// </summary>
    public static class ContactSearchHelper
    {
        // Ignores capital letters and accents, so "jurgen" finds "Jürgen".
        private const CompareOptions MatchOptions = CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace;

        /// <summary>
        /// Returns the contacts whose name contains every word of the query, in any order.
        /// An empty query returns all contacts.
        /// </summary>
        public static List<ContactViewModel> Filter(IEnumerable<ContactViewModel> contacts, string query)
        {
            string[] words = query.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            if (words.Length == 0)
                return [.. contacts];

            CompareInfo compare = CultureInfo.CurrentCulture.CompareInfo;

            return [.. contacts.Where(c => words.All(word => compare.IndexOf(c.DisplayName, word, MatchOptions) >= 0))];
        }
    }
}