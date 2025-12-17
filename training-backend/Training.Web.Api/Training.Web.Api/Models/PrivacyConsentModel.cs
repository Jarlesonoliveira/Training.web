namespace Training.Web.Api.Models
{
    public class PrivacyConsentModel
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public DateTime ConsentDate { get; set; }
        public string PolicyVersion { get; set; }
    }
}
