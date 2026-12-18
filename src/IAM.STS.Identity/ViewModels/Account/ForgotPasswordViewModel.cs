using IAM.STS.Identity.Resources;
using System.ComponentModel.DataAnnotations;

namespace IAM.STS.Identity.ViewModels.Account
{
    public class ForgotPasswordViewModel
    {
        [Display(ResourceType = typeof(AnnotationResource), Name = "Email")]
        [Required(ErrorMessageResourceType = typeof(AnnotationResource), ErrorMessageResourceName = "Required")]
        [EmailAddress(ErrorMessageResourceType = typeof(AnnotationResource), ErrorMessageResourceName = "EmailValid")]
        public string Email { get; set; }
    }
}








