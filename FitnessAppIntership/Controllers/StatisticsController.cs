using FitnessAppIntership.Data.Entities;
using FitnessAppIntership.Models;
using FitnessAppIntership.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitnessAppIntership.Controllers
{
    [Authorize(Roles = "admin")]
    public class StatisticsController(IMemberListService mlService, ISubscriptionService sService, ITrainingService tService, ICoachService cService) : Controller
    {
        public IActionResult Index()
        {
            return View(new StatisticsViewModel()
            {
                ActiveMembersCount = mlService.ListAllMembers().Where(x => x.Active).Count(),
                SubscriptionsExpiringIn7Days = sService.GetAllSubscriptions().Where(x => DateTime.Now <= x.ExpirationDate && x.ExpirationDate <= DateTime.Now.AddDays(7)).ToList(),
                SubscriptionsExpiringIn30Days = sService.GetAllSubscriptions().Where(x => DateTime.Now <= x.ExpirationDate && x.ExpirationDate <= DateTime.Now.AddDays(30)).ToList(),
                IncomeOfSubscriptionTypes = sService.GetAllSubscriptions().GroupBy(x => x.SubscriptionType).Select(x => KeyValuePair.Create(x.Key, x.Sum(y => y.PaidAmount))),
                IncomeOfUsers = sService.GetAllSubscriptions().GroupBy(x => x.ResponsibleUser).Select(x => KeyValuePair.Create(x.Key, x.Sum(y => y.PaidAmount))),
                IncomeForPeriod = 0,
                MembersInPeriod = [],
                AverageMembers = tService.ListAllTrainings().Sum(x => x.Members.Count) / (decimal)tService.ListAllTrainings().Count,
                MostPopularTrainings = tService.ListAllTrainings().GroupBy(x => x.Type).Select(x => KeyValuePair.Create(x.Key, x.Sum(y => y.Members.Count))).OrderByDescending(x => x.Value).ToList(),
                CoachWorkload = cService.ListAllCoaches().Select(x => KeyValuePair.Create(x, x.Trainings.Count)).OrderByDescending(x => x.Value).ToList()
            });
        }
        [HttpPost]
        public IActionResult Index(StatisticsViewModel model)
        {
            return View(new StatisticsViewModel()
            {
                ActiveMembersCount = mlService.ListAllMembers().Where(x => x.Active).Count(),
                SubscriptionsExpiringIn7Days = sService.GetAllSubscriptions().Where(x => DateTime.Now <= x.ExpirationDate && x.ExpirationDate <= DateTime.Now.AddDays(7)).ToList(),
                SubscriptionsExpiringIn30Days = sService.GetAllSubscriptions().Where(x => DateTime.Now <= x.ExpirationDate && x.ExpirationDate <= DateTime.Now.AddDays(30)).ToList(),
                IncomeOfSubscriptionTypes = sService.GetAllSubscriptions().GroupBy(x => x.SubscriptionType).Select(x => KeyValuePair.Create(x.Key, x.Sum(y => y.PaidAmount))),
                IncomeOfUsers = sService.GetAllSubscriptions().GroupBy(x => x.ResponsibleUser).Select(x => KeyValuePair.Create(x.Key, x.Sum(y => y.PaidAmount))),
                IncomeForPeriod = sService.GetAllSubscriptions().Where(x => model.StartDate <= x.DateOfPurchase && x.DateOfPurchase <= model.EndDate).Sum(x => x.PaidAmount),
                MembersInPeriod = mlService.ListAllMembers().Where(x => model.StartDate <= x.JoinDate && x.JoinDate <= model.EndDate).ToList(),
                AverageMembers = tService.ListAllTrainings().Sum(x => x.Members.Count) / (decimal)tService.ListAllTrainings().Count,
                MostPopularTrainings = tService.ListAllTrainings().GroupBy(x => x.Type).Select(x => KeyValuePair.Create(x.Key, x.Sum(y => y.Members.Count))).OrderByDescending(x => x.Value).ToList(),
                CoachWorkload = cService.ListAllCoaches().Select(x => KeyValuePair.Create(x, x.Trainings.Count)).OrderByDescending(x => x.Value).ToList()
            });
        }
    }
}
