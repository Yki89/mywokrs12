using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HiringProcess
{
    
    public class VacancyRequest
    {
        public int Id { get; set; }
        public string Department { get; set; }
        public string Position { get; set; }
        public string Requirements { get; set; }
        public bool IsApproved { get; set; }
        public string RejectionReason { get; set; }
    }

    public class Candidate
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Resume { get; set; }
        public bool IsHrInterviewPassed { get; set; }
        public bool IsTechInterviewPassed { get; set; }
        public bool IsOfferAccepted { get; set; }
    }

    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Department { get; set; }
        public DateTime HireDate { get; set; }
    }

    
    public class DepartmentHead
    {
        public VacancyRequest CreateVacancyRequest(string department, string position, string requirements)
        {
            Console.WriteLine($"[Руководитель] Создана заявка на вакансию: {position} в отдел {department}");
            return new VacancyRequest
            {
                Id = new Random().Next(1000, 9999),
                Department = department,
                Position = position,
                Requirements = requirements
            };
        }

        public void ReviseRequest(VacancyRequest request, string feedback)
        {
            Console.WriteLine($"[Руководитель] Дорабатываю заявку #{request.Id}. Замечания: {feedback}");
            request.Requirements += $"\n(Доработано: {feedback})";
        }

        public void ConductTechnicalInterview(Candidate candidate)
        {
            bool passed = new Random().Next(0, 2) == 1;
            candidate.IsTechInterviewPassed = passed;
            Console.WriteLine($"[Руководитель] Тех. собеседование с {candidate.Name}: {(passed ? "ПРОЙДЕН" : "НЕ ПРОЙДЕН")}");
        }
    }

    public class HRDepartment
    {
        public bool ValidateRequest(VacancyRequest request, out string rejectionReason)
        {
            rejectionReason = null;

            if (string.IsNullOrWhiteSpace(request.Position))
            {
                rejectionReason = "Не указана должность";
                return false;
            }

            if (string.IsNullOrWhiteSpace(request.Requirements))
            {
                rejectionReason = "Не указаны требования";
                return false;
            }

            Console.WriteLine($"[HR] Заявка #{request.Id} проверена и утверждена");
            request.IsApproved = true;
            return true;
        }

        public void PublishVacancy(VacancyRequest request)
        {
            Console.WriteLine($"[HR] Вакансия '{request.Position}' опубликована на сайте компании");
        }

        public bool ReviewCandidate(Candidate candidate, VacancyRequest request)
        {
            
            bool isFit = candidate.Resume.Contains(request.Requirements.Split(' ')[0])
                         || new Random().Next(0, 2) == 1;

            Console.WriteLine($"[HR] Проверка анкеты {candidate.Name}: {(isFit ? "ПОДХОДИТ" : "НЕ ПОДХОДИТ")}");
            return isFit;
        }

        public void ConductHRInterview(Candidate candidate)
        {
            bool passed = new Random().Next(0, 2) == 1;
            candidate.IsHrInterviewPassed = passed;
            Console.WriteLine($"[HR] Первичное интервью с {candidate.Name}: {(passed ? "ПРОЙДЕН" : "НЕ ПРОЙДЕН")}");
        }

        public void SendOffer(Candidate candidate, VacancyRequest request)
        {
            Console.WriteLine($"[HR] Отправлен оффер кандидату {candidate.Name} на позицию {request.Position}");
        }

        public void NotifyITDepartment(Employee employee)
        {
            Console.WriteLine($"[HR] IT-отдел уведомлен о необходимости настройки рабочего места для {employee.Name}");
        }
    }

    public class SystemDatabase
    {
        private static List<Employee> _employees = new List<Employee>();

        public Employee AddNewEmployee(Candidate candidate, VacancyRequest request)
        {
            var employee = new Employee
            {
                Id = _employees.Count + 1,
                Name = candidate.Name,
                Department = request.Department,
                HireDate = DateTime.Now
            };
            _employees.Add(employee);
            Console.WriteLine($"[Система] Сотрудник {employee.Name} добавлен в БД (ID: {employee.Id})");
            return employee;
        }
    }

    
    public class HiringProcessOrchestrator
    {
        private DepartmentHead _head;
        private HRDepartment _hr;
        private SystemDatabase _db;

        public HiringProcessOrchestrator()
        {
            _head = new DepartmentHead();
            _hr = new HRDepartment();
            _db = new SystemDatabase();
        }

        public async Task RunAsync()
        {
            Console.WriteLine("\n========== НАЧАЛО ПРОЦЕССА НАЙМА ==========\n");

            
            var request = _head.CreateVacancyRequest("IT", "Senior .NET Developer",
                "Знание C#, ASP.NET Core, SQL, опыт от 3 лет");

            bool isRequestValid = _hr.ValidateRequest(request, out string rejectionReason);

            while (!isRequestValid)
            {
                Console.WriteLine($"[Система] Заявка отклонена: {rejectionReason}");
                _head.ReviseRequest(request, rejectionReason);
                isRequestValid = _hr.ValidateRequest(request, out rejectionReason);
            }

            
            _hr.PublishVacancy(request);

            
            var candidates = GenerateCandidates();
            var suitableCandidates = new List<Candidate>();

            foreach (var candidate in candidates)
            {
                if (_hr.ReviewCandidate(candidate, request))
                {
                    suitableCandidates.Add(candidate);
                }
            }

            
            foreach (var candidate in suitableCandidates)
            {
                Console.WriteLine($"\n--- Собеседование с {candidate.Name} ---");

                _hr.ConductHRInterview(candidate);
                _head.ConductTechnicalInterview(candidate);

                if (candidate.IsHrInterviewPassed && candidate.IsTechInterviewPassed)
                {
                    _hr.SendOffer(candidate, request);

                    
                    await Task.Delay(500);
                    candidate.IsOfferAccepted = new Random().Next(0, 2) == 1;

                    if (candidate.IsOfferAccepted)
                    {
                        Console.WriteLine($"[Кандидат] {candidate.Name} ПРИНЯЛ оффер");

                        
                        var employee = _db.AddNewEmployee(candidate, request);
                        _hr.NotifyITDepartment(employee);

                        Console.WriteLine($"\n✅ УСПЕХ! Сотрудник {employee.Name} принят на работу!");
                        return;
                    }
                    else
                    {
                        Console.WriteLine($"[Кандидат] {candidate.Name} ОТКЛОНИЛ оффер");
                    }
                }
                else
                {
                    Console.WriteLine($"[Система] Кандидат {candidate.Name} ОТКЛОНЕН по результатам собеседований");
                }
            }

            Console.WriteLine("\n❌ Процесс завершен: подходящий кандидат не найден");
        }

        private List<Candidate> GenerateCandidates()
        {
            return new List<Candidate>
            {
                new Candidate { Id = 1, Name = "Иван Иванов", Resume = "C#, ASP.NET Core, 5 лет опыта" },
                new Candidate { Id = 2, Name = "Петр Петров", Resume = "Java, Spring, 2 года опыта" },
                new Candidate { Id = 3, Name = "Сидор Сидоров", Resume = "C#, Entity Framework, 4 года" }
            };
        }
    }

   
    class Program
    {
        static async Task Main(string[] args)
        {
            var orchestrator = new HiringProcessOrchestrator();
            await orchestrator.RunAsync();
        }
    }
}