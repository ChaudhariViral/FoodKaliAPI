using System;
using System.ComponentModel.DataAnnotations;

namespace FoodKaliAPI.Models
{
    public class FoodDonation
    {
        [Key]
        public int DonationId { get; set; }

        public string FoodTitle { get; set; }

        public string FoodDescription { get; set; }

        public string Quantity { get; set; }

        public string Location { get; set; }

        public DateTime PickupTime { get; set; }

        public DateTime ExpiryTime { get; set; }

        public int DonorId { get; set; }

        public string Status { get; set; }

        public DateTime CreatedAt { get; set; }

        public User Donor { get; set; }
    }
}