using System;
using System.ComponentModel.DataAnnotations;

namespace FoodKaliAPI.Models
{
    public class PickupRequest
    {
        [Key]
        public int RequestId { get; set; }

        public int DonationId { get; set; }

        public int VolunteerId { get; set; }

        public string RequestStatus { get; set; }

        public DateTime? AcceptedAt { get; set; }

        public FoodDonation Donation { get; set; }

        public User Volunteer { get; set; }
    }
}