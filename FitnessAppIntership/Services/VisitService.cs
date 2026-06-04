using FitnessAppIntership.Data;
using FitnessAppIntership.Data.Entities;
using FitnessAppIntership.Services.Interfaces;

namespace FitnessAppIntership.Services
{
    public class VisitService : IVisitService
    {
        private readonly ApplicationDbContext context;

        public VisitService(ApplicationDbContext context)
        {
            this.context = context;
        }

        public void CreateVisit(VisitEntity visit)
        {
            context.Visits.Add(visit);
            context.SaveChanges();
        }

        public ICollection<VisitEntity> ListVisitsInTimePeriod(
            DateTime startDate,
            DateTime endDate)
        {
            startDate = startDate.Date;
            if (endDate != DateTime.MaxValue)
                endDate = endDate.Date.AddDays(1).AddSeconds(-1);
            return context.Visits
                .Where(v => v.VisitTime >= startDate &&
                            v.VisitTime <= endDate)
                 .OrderByDescending(v => v.VisitTime)
                .ToList();
        }
    }
}
