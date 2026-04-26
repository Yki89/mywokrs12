using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BookingSystem
{
   
    public class Venue
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public int Capacity { get; set; }
        public decimal PricePerDay { get; set; }
        public List<DateTime> BookedDates { get; set; } = new List<DateTime>();

        public bool IsAvailable(DateTime date)
        {
            return !BookedDates.Contains(date.Date);
        }
    }

    public class BookingRequest
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public string ClientName { get; set; }
        public int VenueId { get; set; }
        public DateTime EventDate { get; set; }
        public string EventType { get; set; }
        public decimal TotalAmount { get; set; }
        public bool IsPaid { get; set; }
        public bool IsConfirmed { get; set; }
    }

    public class TaskItem
    {
        public string Name { get; set; }
        public string AssignedTo { get; set; }
        public bool IsCompleted { get; set; }
    }

    public class Feedback
    {
        public int ClientId { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; }
        public DateTime Date { get; set; }
    }

   
    public class VenueService
    {
        private List<Venue> _venues;

        public VenueService()
        {
            _venues = new List<Venue>
            {
                new Venue { Id = 1, Name = "Grand Hall", Capacity = 200, PricePerDay = 50000, Address = "ул. Центральная, 1" },
                new Venue { Id = 2, Name = "Business Center", Capacity = 50, PricePerDay = 20000, Address = "ул. Деловая, 10" },
                new Venue { Id = 3, Name = "Garden Terrace", Capacity = 100, PricePerDay = 35000, Address = "ул. Парковая, 5" }
            };
        }

        public List<Venue> GetAvailableVenues(DateTime date)
        {
            return _venues.Where(v => v.IsAvailable(date)).ToList();
        }

        public Venue GetVenueById(int id)
        {
            return _venues.FirstOrDefault(v => v.Id == id);
        }

        public void BookVenue(int venueId, DateTime date)
        {
            var venue = GetVenueById(venueId);
            if (venue != null)
            {
                venue.BookedDates.Add(date.Date);
                Console.WriteLine($"[Система] Площадка '{venue.Name}' забронирована на {date:dd.MM.yyyy}");
            }
        }
    }

    public class PaymentGateway
    {
        public async Task<PaymentResult> ProcessPaymentAsync(int clientId, decimal amount)
        {
            Console.WriteLine($"[Платежный шлюз] Обработка платежа {amount} руб. от клиента #{clientId}");
            await Task.Delay(1000); 

            
            bool isSuccessful = new Random().Next(1, 101) <= 80;

            return new PaymentResult
            {
                IsSuccessful = isSuccessful,
                TransactionId = isSuccessful ? Guid.NewGuid().ToString() : null,
                ErrorMessage = isSuccessful ? null : "Недостаточно средств на счете"
            };
        }
    }

    public class PaymentResult
    {
        public bool IsSuccessful { get; set; }
        public string TransactionId { get; set; }
        public string ErrorMessage { get; set; }
    }

    public class NotificationService
    {
        public void NotifyClient(string clientName, string message)
        {
            Console.WriteLine($"[Уведомление для {clientName}] {message}");
        }

        public void NotifyAdmin(string message)
        {
            Console.WriteLine($"[Уведомление администратору] {message}");
        }

        public void NotifyContractor(string contractorName, string task)
        {
            Console.WriteLine($"[Уведомление подрядчика {contractorName}] Задача: {task}");
        }

        public void NotifyManager(string message)
        {
            Console.WriteLine($"[Уведомление менеджеру] {message}");
        }
    }

    public class TaskService
    {
        private List<TaskItem> _tasks = new List<TaskItem>();

        public void CreateTasksForEvent(string eventType)
        {
            Console.WriteLine($"[Система] Создание задач для мероприятия типа '{eventType}'");

            var tasks = new List<TaskItem>
            {
                new TaskItem { Name = "Установка декораций", AssignedTo = "Декоратор" },
                new TaskItem { Name = "Подготовка оборудования", AssignedTo = "Технический подрядчик" },
                new TaskItem { Name = "Организация кейтеринга", AssignedTo = "Кейтеринг" },
                new TaskItem { Name = "Охрана мероприятия", AssignedTo = "Охранное агентство" }
            };

            _tasks.AddRange(tasks);

            foreach (var task in tasks)
            {
                Console.WriteLine($"  - {task.Name} ({task.AssignedTo})");
            }
        }

        public async Task AssignAndExecuteTasksAsync(NotificationService notifier)
        {
            Console.WriteLine("\n[Система] Распределение задач по подрядчикам...");

            var tasksWithContractors = _tasks.Select(t => (t.Name, t.AssignedTo)).ToList();

            
            await Parallel.ForEachAsync(tasksWithContractors, async (task, _) =>
            {
                notifier.NotifyContractor(task.AssignedTo, task.Name);
                await Task.Delay(500); 
                Console.WriteLine($"  ✓ Подрядчик {task.AssignedTo} выполнил задачу: {task.Name}");
            });

            Console.WriteLine("[Система] Все задачи выполнены");
        }
    }

    public class FeedbackService
    {
        private List<Feedback> _feedbacks = new List<Feedback>();

        public async Task<Feedback> CollectFeedbackAsync(int clientId, string clientName)
        {
            Console.WriteLine($"\n[Система] Запрос отзыва у клиента {clientName}");
            await Task.Delay(500);

            
            var feedback = new Feedback
            {
                ClientId = clientId,
                Rating = new Random().Next(3, 6),
                Comment = "Мероприятие прошло отлично!",
                Date = DateTime.Now
            };

            _feedbacks.Add(feedback);
            Console.WriteLine($"[Клиент] Оценка: {feedback.Rating}/5, {feedback.Comment}");

            return feedback;
        }

        public void SendReportToManager(NotificationService notifier)
        {
            if (_feedbacks.Any())
            {
                var avgRating = _feedbacks.Average(f => f.Rating);
                var report = $"Отчет по отзывам: {_feedbacks.Count} отзывов, средняя оценка {avgRating:F1}/5";
                notifier.NotifyManager(report);
            }
            else
            {
                notifier.NotifyManager("Отзывов пока нет");
            }
        }
    }

    
    public class BookingOrchestrator
    {
        private VenueService _venueService;
        private PaymentGateway _paymentGateway;
        private NotificationService _notifier;
        private TaskService _taskService;
        private FeedbackService _feedbackService;

        public BookingOrchestrator()
        {
            _venueService = new VenueService();
            _paymentGateway = new PaymentGateway();
            _notifier = new NotificationService();
            _taskService = new TaskService();
            _feedbackService = new FeedbackService();
        }

        public async Task<bool> ProcessBookingAsync(int clientId, string clientName, DateTime desiredDate, string eventType)
        {
            Console.WriteLine("\n========== НАЧАЛО ПРОЦЕССА БРОНИРОВАНИЯ ==========\n");

            
            Console.WriteLine($"Клиент {clientName} запрашивает доступность на {desiredDate:dd.MM.yyyy}");

            var availableVenues = _venueService.GetAvailableVenues(desiredDate);

            if (!availableVenues.Any())
            {
                _notifier.NotifyClient(clientName, "К сожалению, на выбранную дату нет доступных площадок. Предлагаем другие даты.");
                return false;
            }

            var selectedVenue = availableVenues.First();
            Console.WriteLine($"Доступные площадки найдены. Рекомендуем: {selectedVenue.Name} ({selectedVenue.PricePerDay} руб/день)");
            _notifier.NotifyClient(clientName, $"Площадка {selectedVenue.Name} доступна. Стоимость: {selectedVenue.PricePerDay} руб.");

            
            Console.WriteLine($"\nКлиент {clientName} подтверждает бронирование {selectedVenue.Name}");

            var bookingRequest = new BookingRequest
            {
                Id = new Random().Next(1000, 9999),
                ClientId = clientId,
                ClientName = clientName,
                VenueId = selectedVenue.Id,
                EventDate = desiredDate,
                EventType = eventType,
                TotalAmount = selectedVenue.PricePerDay
            };

           
            var paymentResult = await _paymentGateway.ProcessPaymentAsync(clientId, bookingRequest.TotalAmount);

            if (!paymentResult.IsSuccessful)
            {
                _notifier.NotifyClient(clientName, $"Платеж отклонен: {paymentResult.ErrorMessage}. Пожалуйста, повторите оплату.");
                return false;
            }

            
            bookingRequest.IsPaid = true;
            bookingRequest.IsConfirmed = true;
            _venueService.BookVenue(selectedVenue.Id, desiredDate);

            _notifier.NotifyClient(clientName, $"✅ Бронирование подтверждено! ID: {bookingRequest.Id}");
            _notifier.NotifyAdmin($"Новое бронирование #{bookingRequest.Id}: {clientName}, {selectedVenue.Name}, {desiredDate:dd.MM.yyyy}");

           
            _taskService.CreateTasksForEvent(eventType);
            await _taskService.AssignAndExecuteTasksAsync(_notifier);

            
            Console.WriteLine($"\n[Система] Ожидание даты мероприятия {desiredDate:dd.MM.yyyy}...");
            await Task.Delay(500);

            var feedback = await _feedbackService.CollectFeedbackAsync(clientId, clientName);
            _feedbackService.SendReportToManager(_notifier);

            Console.WriteLine("\n========== ПРОЦЕСС БРОНИРОВАНИЯ ЗАВЕРШЕН УСПЕШНО ==========");
            return true;
        }
    }

    class Program
    {
        static async Task Main(string[] args)
        {
            var orchestrator = new BookingOrchestrator();

            
            await orchestrator.ProcessBookingAsync(
                clientId: 1,
                clientName: "ООО Ромашка",
                desiredDate: DateTime.Now.AddDays(30),
                eventType: "Корпоратив"
            );
        }
    }
}