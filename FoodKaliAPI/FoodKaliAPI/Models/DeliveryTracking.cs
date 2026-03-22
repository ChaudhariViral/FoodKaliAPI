using System;
using System.ComponentModel.DataAnnotations;
namespace FoodKaliAPI.Models
{
    public class DeliveryTracking
    {
        [Key]
        public int TrackingId { get; set; }

        public int DonationId { get; set; }

        public int VolunteerId { get; set; }

        public string Status { get; set; }

        public DateTime? DeliveredAt { get; set; }

        public string Notes { get; set; }

        public FoodDonation Donation { get; set; }

        public User Volunteer { get; set; }
    }
}