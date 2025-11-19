namespace SecureTodoApi.Models
{
    public class TodoItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // FOREIGN KEY (Yabancı Anahtar)
        // İlişki kurarken standart: [ClassAdı]Id
        public int UserId { get; set; }  // Burası int olmalı!

        // NAVIGATION PROPERTY
        // Kod içinde "todo.User.Username" diyebilmek için.
        public User User { get; set; }
    }
}