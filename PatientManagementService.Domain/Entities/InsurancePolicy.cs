namespace PatientManagementService.Domain.Entities
{
    public class InsurancePolicy
    {
        public Guid Id { get; set; }
        public Guid PatientId { get; set; }
        public string ProviderName { get; set; }
        public string PolicyNumber { get; set; }
        public string GroupNumber { get; set; }
        public string CoverageDetails { get; set; }
        public DateTime EffectiveDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }

        // Navigation property for Patient
        public Patient Patient { get; set; }
    }
}
