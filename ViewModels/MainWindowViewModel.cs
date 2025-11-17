using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using StudentPayment.AvaloniaClient.Models;
using StudentPayment.AvaloniaClient.Services;

namespace StudentPayment.AvaloniaClient.ViewModels;

public class MainWindowViewModel : ObservableObject
{
    private readonly StudentPaymentApiClient _api;

    public ObservableCollection<StudentDto> Students { get; } = new();
    public ObservableCollection<PriceListDto> PriceLists { get; } = new();

    private StudentDto? _selectedStudent;
    public StudentDto? SelectedStudent
    {
        get => _selectedStudent;
        set => SetProperty(ref _selectedStudent, value);
    }

    private PriceListDto? _selectedPriceList;
    public PriceListDto? SelectedPriceList
    {
        get => _selectedPriceList;
        set => SetProperty(ref _selectedPriceList, value);
    }

    private string? _errorMessage;
    public string? ErrorMessage
    {
        get => _errorMessage;
        set => SetProperty(ref _errorMessage, value);
    }

    // Students commands
    public ICommand ReloadCommand { get; }
    public ICommand AddCommand { get; }
    public ICommand SaveCommand { get; }
    public ICommand DeleteCommand { get; }

    // PriceLists commands
    public ICommand AddPriceCommand { get; }
    public ICommand SavePriceCommand { get; }
    public ICommand DeletePriceCommand { get; }

    public MainWindowViewModel(StudentPaymentApiClient api)
    {
        _api = api;

        // students
        ReloadCommand = new RelayCommand(async _ => await LoadAsync());
        AddCommand    = new RelayCommand(_ => AddStudent());
        SaveCommand   = new RelayCommand(async _ => await SaveStudentAsync());
        DeleteCommand = new RelayCommand(async _ => await DeleteStudentAsync());

        // price lists
        AddPriceCommand    = new RelayCommand(_ => AddPrice());
        SavePriceCommand   = new RelayCommand(async _ => await SavePriceAsync());
        DeletePriceCommand = new RelayCommand(async _ => await DeletePriceAsync());

        _ = LoadAsync();
    }

    public async Task LoadAsync()
    {
        try
        {
            ErrorMessage = null;

            // Students
            Students.Clear();
            var students = await _api.GetStudentsAsync();
            foreach (var s in students)
                Students.Add(s);

            // PriceLists
            PriceLists.Clear();
            var prices = await _api.GetPriceListsAsync();
            foreach (var p in prices)
            {
                p.IsNew = false;
                PriceLists.Add(p);
            }

            SelectedStudent    = Students.FirstOrDefault();
            SelectedPriceList  = PriceLists.FirstOrDefault();
        }
        catch (Exception ex)
        {
            ErrorMessage = "Не удалось загрузить данные: " + ex.Message;
            Console.WriteLine(ex);
        }
    }

    // ---------- Students ----------

    private void AddStudent()
    {
        ErrorMessage = null;

        var newStudent = new StudentDto
        {
            FullName = "Новый студент",
            AdmissionYear = System.DateTime.Now.Year,
            SpecialtyCode = PriceLists.FirstOrDefault()?.SpecialtyCode ?? string.Empty,
            PaidAmount = 0m
        };

        Students.Add(newStudent);
        SelectedStudent = newStudent;
    }

    private async Task SaveStudentAsync()
    {
        if (SelectedStudent is null)
            return;

        if (string.IsNullOrWhiteSpace(SelectedStudent.FullName))
        {
            ErrorMessage = "ФИО не может быть пустым.";
            return;
        }

        try
        {
            ErrorMessage = null;

            if (SelectedStudent.Id == 0)
            {
                var created = await _api.CreateStudentAsync(SelectedStudent);
                if (created is not null)
                {
                    SelectedStudent.Id = created.Id;
                }
            }
            else
            {
                await _api.UpdateStudentAsync(SelectedStudent);
            }

            await ReloadStudentsOnlyAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = "Ошибка при сохранении студента: " + ex.Message;
            Console.WriteLine(ex);
        }
    }

    private async Task ReloadStudentsOnlyAsync()
    {
        try
        {
            var currentId = SelectedStudent?.Id;

            Students.Clear();
            var students = await _api.GetStudentsAsync();
            foreach (var s in students)
                Students.Add(s);

            SelectedStudent = Students.FirstOrDefault(s => s.Id == currentId)
                              ?? Students.FirstOrDefault();
        }
        catch (Exception ex)
        {
            ErrorMessage = "Ошибка при обновлении списка студентов: " + ex.Message;
            Console.WriteLine(ex);
        }
    }

    private async Task DeleteStudentAsync()
    {
        if (SelectedStudent is null || SelectedStudent.Id == 0)
            return;

        try
        {
            ErrorMessage = null;

            var idToDelete = SelectedStudent.Id;

            await _api.DeleteStudentAsync(idToDelete);

            var item = Students.FirstOrDefault(s => s.Id == idToDelete);
            if (item is not null)
                Students.Remove(item);

            SelectedStudent = Students.FirstOrDefault();
        }
        catch (Exception ex)
        {
            ErrorMessage = "Ошибка при удалении студента: " + ex.Message;
            Console.WriteLine(ex);
        }
    }

    // ---------- PriceLists ----------

    private void AddPrice()
    {
        ErrorMessage = null;

        var price = new PriceListDto
        {
            SpecialtyCode = "",
            SpecialtyName = "",
            AnnualFee = 0m,
            IsNew = true
        };

        PriceLists.Add(price);
        SelectedPriceList = price;
    }

    private async Task SavePriceAsync()
    {
        if (SelectedPriceList is null)
            return;

        if (string.IsNullOrWhiteSpace(SelectedPriceList.SpecialtyCode))
        {
            ErrorMessage = "Код специальности не может быть пустым.";
            return;
        }

        try
        {
            ErrorMessage = null;

            if (SelectedPriceList.IsNew)
            {
                await _api.CreatePriceListAsync(SelectedPriceList);
            }
            else
            {
                await _api.UpdatePriceListAsync(SelectedPriceList.SpecialtyCode, SelectedPriceList);
            }

            await ReloadPriceListsOnlyAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = "Ошибка при сохранении прайс-листа: " + ex.Message;
            Console.WriteLine(ex);
        }
    }

    private async Task ReloadPriceListsOnlyAsync()
    {
        try
        {
            var currentCode = SelectedPriceList?.SpecialtyCode;

            PriceLists.Clear();
            var prices = await _api.GetPriceListsAsync();
            foreach (var p in prices)
            {
                p.IsNew = false;
                PriceLists.Add(p);
            }

            SelectedPriceList = PriceLists.FirstOrDefault(p => p.SpecialtyCode == currentCode)
                                ?? PriceLists.FirstOrDefault();
        }
        catch (Exception ex)
        {
            ErrorMessage = "Ошибка при обновлении прайс-листа: " + ex.Message;
            Console.WriteLine(ex);
        }
    }

    private async Task DeletePriceAsync()
    {
        if (SelectedPriceList is null)
            return;

        try
        {
            ErrorMessage = null;

            if (SelectedPriceList.IsNew)
            {
                // ещё не создан на сервере – просто убираем локально
                PriceLists.Remove(SelectedPriceList);
            }
            else
            {
                var code = SelectedPriceList.SpecialtyCode;
                await _api.DeletePriceListAsync(code);
                var item = PriceLists.FirstOrDefault(p => p.SpecialtyCode == code);
                if (item is not null)
                    PriceLists.Remove(item);
            }

            SelectedPriceList = PriceLists.FirstOrDefault();
        }
        catch (Exception ex)
        {
            ErrorMessage = "Ошибка при удалении прайс-листа: " + ex.Message;
            Console.WriteLine(ex);
        }
    }
}
