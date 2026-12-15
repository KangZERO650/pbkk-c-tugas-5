namespace StudentManager.Models;

public sealed class Student
{
    public int Id { get; set; }
    public string NIM { get; set; } = string.Empty;
    public string Nama { get; set; } = string.Empty;
    public string Jurusan { get; set; } = string.Empty;
    public string Gender { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    public Student Clone() => new()
    {
        Id = Id,
        NIM = NIM,
        Nama = Nama,
        Jurusan = Jurusan,
        Gender = Gender,
        Email = Email
    };
}
