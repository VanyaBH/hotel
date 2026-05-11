namespace hotel.Models
{
    public class LookupItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal? Price { get; set; }
        public string Description { get; set; }

        public string DisplayText
        {
            get
            {
                if (string.IsNullOrWhiteSpace(Name))
                {
                    return string.Empty;
                }

                if (!string.IsNullOrWhiteSpace(Description) && Price.HasValue)
                {
                    return string.Format("{0} — {1}, {2:0.##} ₽/сутки", Name, Description, Price.Value);
                }

                if (Price.HasValue)
                {
                    return string.Format("{0} — {1:0.##} ₽/сутки", Name, Price.Value);
                }

                return Name;
            }
        }

        public override string ToString()
        {
            return DisplayText;
        }
    }
}
