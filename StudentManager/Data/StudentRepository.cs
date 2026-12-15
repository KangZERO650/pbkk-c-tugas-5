using Microsoft.Data.SqlClient;
using StudentManager.Models;

namespace StudentManager.Data;

public sealed class StudentRepository
{
    private const string DefaultConnectionString =
        "Server=localhost,1433;Database=StudentDB;User Id=sa;Password=Pbkk@2026Strong!;TrustServerCertificate=True;Encrypt=False;";

    private readonly string _connectionString;

    public StudentRepository(string? connectionString = null)
    {
        _connectionString = string.IsNullOrWhiteSpace(connectionString)
            ? (Environment.GetEnvironmentVariable("STUDENT_MANAGER_CONN") ?? DefaultConnectionString)
            : connectionString;
    }

    public List<Student> GetAll()
    {
        var list = new List<Student>();
        const string sql = "SELECT Id, NIM, Nama, Jurusan, Gender, Email FROM Students ORDER BY Id DESC;";

        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(sql, conn);
        conn.Open();

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(MapStudent(reader));
        }

        return list;
    }

    public void Insert(Student student)
    {
        const string sql = """
            INSERT INTO Students (NIM, Nama, Jurusan, Gender, Email)
            VALUES (@NIM, @Nama, @Jurusan, @Gender, @Email);
            """;

        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(sql, conn);
        AddStudentParameters(cmd, student);
        conn.Open();
        cmd.ExecuteNonQuery();
    }

    public void Update(Student student)
    {
        const string sql = """
            UPDATE Students
            SET NIM = @NIM,
                Nama = @Nama,
                Jurusan = @Jurusan,
                Gender = @Gender,
                Email = @Email
            WHERE Id = @Id;
            """;

        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Id", student.Id);
        AddStudentParameters(cmd, student);
        conn.Open();
        cmd.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        const string sql = "DELETE FROM Students WHERE Id = @Id;";

        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Id", id);
        conn.Open();
        cmd.ExecuteNonQuery();
    }

    public List<Student> Search(string keyword)
    {
        var list = new List<Student>();
        const string sql = """
            SELECT Id, NIM, Nama, Jurusan, Gender, Email
            FROM Students
            WHERE NIM LIKE @Keyword OR Nama LIKE @Keyword OR Jurusan LIKE @Keyword
            ORDER BY Id DESC;
            """;

        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Keyword", $"%{keyword.Trim()}%");
        conn.Open();

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(MapStudent(reader));
        }

        return list;
    }

    private static void AddStudentParameters(SqlCommand cmd, Student student)
    {
        cmd.Parameters.AddWithValue("@NIM", student.NIM.Trim());
        cmd.Parameters.AddWithValue("@Nama", student.Nama.Trim());
        cmd.Parameters.AddWithValue("@Jurusan", student.Jurusan.Trim());
        cmd.Parameters.AddWithValue("@Gender", student.Gender.Trim());
        cmd.Parameters.AddWithValue("@Email",
            string.IsNullOrWhiteSpace(student.Email) ? DBNull.Value : student.Email.Trim());
    }

    private static Student MapStudent(SqlDataReader reader)
    {
        int idOrd = reader.GetOrdinal("Id");
        int nimOrd = reader.GetOrdinal("NIM");
        int namaOrd = reader.GetOrdinal("Nama");
        int jurusanOrd = reader.GetOrdinal("Jurusan");
        int genderOrd = reader.GetOrdinal("Gender");
        int emailOrd = reader.GetOrdinal("Email");

        return new Student
        {
            Id = reader.GetInt32(idOrd),
            NIM = reader.GetString(nimOrd),
            Nama = reader.GetString(namaOrd),
            Jurusan = reader.GetString(jurusanOrd),
            Gender = reader.GetString(genderOrd),
            Email = reader.IsDBNull(emailOrd) ? string.Empty : reader.GetString(emailOrd)
        };
    }
}
