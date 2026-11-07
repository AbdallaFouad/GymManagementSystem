using GymManagementSystem.DAL.Data.Models.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace GymManagementSystem.BLL.ViewModels.TrainerViewModel
{
    public class CreateTrainerViewModel
    {
        [Required(ErrorMessage = "Name is required.")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name can only contain letters and spaces.")]
        public string Name { get; set; } = default!;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string Email { get; set; } = default!;

        [Required(ErrorMessage = "Phone number is required.")]
        [Phone(ErrorMessage = "Invalid phone number format.")]
        [RegularExpression(@"^(010|011|012|015|)\d{8}$", ErrorMessage = "Phone number must be valid.")]
        public string Phone { get; set; } = default!;

        [Required(ErrorMessage = "Gender is required.")]

        public Gender Gender { get; set; }

        [Required(ErrorMessage = "  Building Number is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Building Number must be a greater than zero.")]
        public int BuildingNumber { get; set; }
        [Required(ErrorMessage = "City is required.")]
        [StringLength(100,MinimumLength =2 , ErrorMessage = "City must be between 2 and 100.")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "City can only contain letters and spaces.")]
        public string City { get; set; } = default!;
        [Required(ErrorMessage = "Street is required.")]
        [StringLength(150, MinimumLength = 2, ErrorMessage = "Street must be between 2 and 150.")]
        [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = "Street can only contain letters , numbers and spaces.")]
        public string Street { get; set; } = default!;

        [Required(ErrorMessage = "Specialities is required.")]
        [EnumDataType(typeof(Specialities))]
        public Specialities Specialities { get; set; }
        [Required(ErrorMessage = "Date of Birth is required.")]
        [DataType(DataType.Date)]
        public DateOnly? DateOfBirth { get; set; }
    }
}
