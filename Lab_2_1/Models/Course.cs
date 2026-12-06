namespace Lab_2_1.Models
{
    internal class Course
    {
        public int Id { get; set; }
        public required string Title { get; set; } = default!;
        public required int Duration { get; set; } = default!;
        public string? Description { get; set; }
    }
}