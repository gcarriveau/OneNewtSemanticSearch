using LinqToOneNote.Abstractions;

namespace OneNewtSemanticSearch
{
    internal class NavItem : INavigable
    {
        public string Id { get; set; }

        public NavItem(string id)
        {
            Id = id;
        }
    }
}
