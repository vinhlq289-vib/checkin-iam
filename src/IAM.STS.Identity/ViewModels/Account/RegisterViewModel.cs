using IAM.STS.Identity.Resources;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace IAM.STS.Identity.ViewModels.Account
{
    public class RegisterViewModel
    {
        [Display(ResourceType = typeof(AnnotationResource), Name = "FullName")]
        [Required(ErrorMessageResourceType = typeof(AnnotationResource), ErrorMessageResourceName = "Required")]
        public string FullName { get; set; }

        // [Display(ResourceType = typeof(AnnotationResource), Name = "Username")]
        // [Required(ErrorMessageResourceType = typeof(AnnotationResource), ErrorMessageResourceName = "Required")] 
        public string UserName { get; set; }

        [Display(ResourceType = typeof(AnnotationResource), Name = "Email")]
        [Required(ErrorMessageResourceType = typeof(AnnotationResource), ErrorMessageResourceName = "Required")]
        [EmailAddress(ErrorMessageResourceType = typeof(AnnotationResource), ErrorMessageResourceName = "EmailValid")]
        [Remote("_AjaxVerifyEmail", "Account", ErrorMessageResourceType = typeof(AnnotationResource), ErrorMessageResourceName = "EmailUse", HttpMethod = "Post")]
        public string Email { get; set; }

        //[Display(ResourceType = typeof(AnnotationResource), Name = "PhoneNumber")]
        //[Required(ErrorMessageResourceType = typeof(AnnotationResource), ErrorMessageResourceName = "Required")]
        //[Remote("_AjaxVerifyPhone", "Account", ErrorMessageResourceType = typeof(AnnotationResource), ErrorMessageResourceName = "PhoneUse", HttpMethod = "Post")]
        public string PhoneNumber { get; set; }

        [Display(ResourceType = typeof(AnnotationResource), Name = "Password")]
        [Required(ErrorMessageResourceType = typeof(AnnotationResource), ErrorMessageResourceName = "Required")]
        [StringLength(100, ErrorMessageResourceType = typeof(AnnotationResource), ErrorMessageResourceName = "StringLengthValid", MinimumLength = 6)]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Display(ResourceType = typeof(AnnotationResource), Name = "ConfirmPassword")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessageResourceType = typeof(AnnotationResource), ErrorMessageResourceName = "CompareValid")]
        public string ConfirmPassword { get; set; }

        public string Code { get; set; }

        public string State { get; set; }

        //[Display(ResourceType = typeof(AnnotationResource), Name = "OTP")]
        //[Required(ErrorMessageResourceType = typeof(AnnotationResource), ErrorMessageResourceName = "Required")]
        public string OTP { get; set; }

        public string OTPKey { get; set; }
        public IEnumerable<ExternalProvider> ExternalProviders { get; set; } = Enumerable.Empty<ExternalProvider>();
        public IEnumerable<ExternalProvider> VisibleExternalProviders => ExternalProviders.Where(x => !String.IsNullOrWhiteSpace(x.DisplayName));
        public string ReturnUrl { get; set; }
    }
}