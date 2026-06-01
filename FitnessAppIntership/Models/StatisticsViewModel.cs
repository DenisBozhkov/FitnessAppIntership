#nullable disable
using FitnessAppIntership.Data.Entities;
using System.ComponentModel;
using System.Diagnostics.Contracts;

namespace FitnessAppIntership.Models
{
    public class StatisticsViewModel
    {
        [DisplayName("Income for period")]
        public decimal IncomeForPeriod { get; set; }
        [DisplayName("Income by subscription types")]
        public IEnumerable<KeyValuePair<SubscriptionTypeEntity, decimal>> IncomeOfSubscriptionTypes { get; set; }
        [DisplayName("Income by users")]
        public IEnumerable<KeyValuePair<AccountEntity, decimal>> IncomeOfUsers { get; set; }
        [DisplayName("Active members count")]
        public int ActiveMembersCount { get; set; }
        [DisplayName("Registered members for period")]
        public IEnumerable<MemberEntity> MembersInPeriod { get; set; }
        [DisplayName("Subscriptions expiring in 7 days")]
        public IEnumerable<SubscriptionEntity> SubscriptionsExpiringIn7Days { get; set; }
        [DisplayName("Subscriptions expiring in 30 days")]
        public IEnumerable<SubscriptionEntity> SubscriptionsExpiringIn30Days { get; set; }
        [DisplayName("Start date")]
        public DateTime StartDate { get; set; } = DateTime.Now;
        [DisplayName("End date")]
        public DateTime EndDate { get; set; } = DateTime.Now;
        [DisplayName("Most popular trainig types")]
        public IEnumerable<KeyValuePair<TrainingTypeEntity, int>> MostPopularTrainings { get; set; }
        [DisplayName("Average enrolled members per training")]
        public decimal AverageMembers { get; set; }
        [DisplayName("Coach workload")]
        public IEnumerable<KeyValuePair<CoachEntity, int>> CoachWorkload { get; set; }
    }
}
