namespace SecureTodoApi.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; } // public yaptık
        public string Role { get; set; }         // public yaptık

        // Profesyonel Dokunuş: Bir kullanıcının birden çok ToDo'su olabilir.
        // Bu ilişkiyi buraya da eklersek ilerde "Ahmet'in görevlerini getir" demek kolay olur.
        // (Zorunlu değil ama tavsiye edilir)
        // public List<TodoItem> Todos { get; set; } 
    }
}