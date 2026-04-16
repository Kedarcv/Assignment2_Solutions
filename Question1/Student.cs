namespace Question1 {
    public class Student {
        public string Name { get; set; } = string.Empty;
        public string ID { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Program { get; set; } = string.Empty;
        public override string ToString() => $"{ID} - {Name} (Age: {Age}, Prog: {Program})";
    }
}