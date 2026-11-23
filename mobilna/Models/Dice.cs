using System;
using System.Collections.Generic;
using System.Text;

namespace mobilna.Models
{
    public class Dice
    {
        public int Value { get; set; }
        public string? ImageUrl { get; set; }

        public Dice(int value, string? imageUrl)
        {
            this.Value = value;
            this.ImageUrl = imageUrl;
        }
    }
}
