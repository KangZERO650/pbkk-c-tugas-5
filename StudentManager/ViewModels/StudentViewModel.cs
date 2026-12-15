using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using StudentManager.Data;
using StudentManager.Models;

namespace StudentManager.ViewModels;

public sealed class StudentViewModel : INotifyPropertyChanged
{
    private readonly StudentRepository _repository = new();
    private Student _selectedStudent = new();
    private Student? _selectedGridStudent;
    private string _searchText = string.Empty;

    public ObservableCollection<Student> Students { get; } = new();

    public Student SelectedStudent
    {
        get => _selectedStudent;
        set
        {
            _selectedStudent = value;
            OnPropertyChanged();
        }
    }

    public Student? SelectedGridStudent
    {
        get => _selectedGridStudent;
        set
        {
            _selectedGridStudent = value;
            OnPropertyChanged();
            if (value is not null)
            {
                SelectedStudent = value.Clone();
            }
        }
    }

    public string SearchText
    {
        get => _searchText;
        set
        {
            _searchText = value;
            OnPropertyChanged();
        }
    }

    // 5 Properti Statistik LINQ (Panel INFORMASI — WPF_Student_Management_Panel_Informasi_Data_Binding.pdf)
    public int TotalStudents => Students.Count;
    public int TotalInformatika => Students.Count(x => x.Jurusan == "Informatika");
    public int TotalSistemInformasi => Students.Count(x => x.Jurusan == "Sistem Informasi");
    public int TotalLakiLaki => Students.Count(x => x.Gender == "Laki-laki");
    public int TotalPerempuan => Students.Count(x => x.Gender == "Perempuan");

    public ICommand SaveCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand ResetCommand { get; }
    public ICommand SearchCommand { get; }

    public event PropertyChangedEventHandler? PropertyChanged;

    public StudentViewModel()
    {
        SaveCommand = new RelayCommand(Save);
        DeleteCommand = new RelayCommand(Delete);
        ResetCommand = new RelayCommand(Reset);
        SearchCommand = new RelayCommand(Search);

        Reset();
        LoadData();
    }

    private void LoadData()
    {
        try
        {
            Students.Clear();
            foreach (Student student in _repository.GetAll())
            {
                Students.Add(student);
            }
            RefreshStatistics();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Gagal terhubung ke SQL Server StudentDB.\nPastikan container Docker SQL Server sudah berjalan dan init_studentdb.sql sudah dieksekusi.\n\nDetail: {ex.Message}",
                "Database Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    private void Save()
    {
        if (string.IsNullOrWhiteSpace(SelectedStudent.NIM) ||
            string.IsNullOrWhiteSpace(SelectedStudent.Nama) ||
            string.IsNullOrWhiteSpace(SelectedStudent.Jurusan) ||
            string.IsNullOrWhiteSpace(SelectedStudent.Gender))
        {
            MessageBox.Show(
                "NIM, Nama, Jurusan, dan Gender wajib diisi!",
                "Validasi Input",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
            return;
        }

        try
        {
            if (SelectedStudent.Id == 0)
            {
                _repository.Insert(SelectedStudent);
                MessageBox.Show("Data mahasiswa berhasil ditambahkan.", "Informasi", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                _repository.Update(SelectedStudent);
                MessageBox.Show("Data mahasiswa berhasil diperbarui.", "Informasi", MessageBoxButton.OK, MessageBoxImage.Information);
            }

            LoadData();
            Reset();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Gagal menyimpan data: {ex.Message}", "Database Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void Delete()
    {
        if (SelectedStudent.Id == 0)
        {
            MessageBox.Show("Pilih mahasiswa pada tabel yang ingin dihapus.", "Peringatan", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var confirm = MessageBox.Show(
            $"Yakin ingin menghapus data {SelectedStudent.Nama} ({SelectedStudent.NIM})?",
            "Konfirmasi Hapus",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (confirm != MessageBoxResult.Yes)
        {
            return;
        }

        try
        {
            _repository.Delete(SelectedStudent.Id);
            LoadData();
            Reset();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Gagal menghapus data: {ex.Message}", "Database Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void Search()
    {
        try
        {
            var results = string.IsNullOrWhiteSpace(SearchText)
                ? _repository.GetAll()
                : _repository.Search(SearchText);

            Students.Clear();
            foreach (Student student in results)
            {
                Students.Add(student);
            }
            RefreshStatistics();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Gagal mencari data: {ex.Message}", "Database Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void Reset()
    {
        SelectedGridStudent = null;
        SelectedStudent = new Student();
    }

    private void RefreshStatistics()
    {
        OnPropertyChanged(nameof(TotalStudents));
        OnPropertyChanged(nameof(TotalInformatika));
        OnPropertyChanged(nameof(TotalSistemInformasi));
        OnPropertyChanged(nameof(TotalLakiLaki));
        OnPropertyChanged(nameof(TotalPerempuan));
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
