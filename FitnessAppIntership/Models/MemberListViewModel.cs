using FitnessAppIntership.Data.Entities;
using FitnessAppIntership.Services;

namespace FitnessAppIntership.Models
{
    public class MemberListViewModel
    {
        public int TotalPages { get; set; } = -1;
        public int EntitiesPerPage { get; set; } = 5;
        public string FilterToken { get; set; } = string.Empty;
        public FilterType FilterType { get; set; } = FilterType.None;
        public int Page { get; set; } = 1;
        public Gender? GenderFilter { get; set; }
        public bool? ActiveFilter { get; set; }
        public List<MemberEntity> Members { get; set; } = [];
    }
}
