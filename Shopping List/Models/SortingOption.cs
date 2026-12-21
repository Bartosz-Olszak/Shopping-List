using System;
using System.Collections.Generic;
using System.Text;

namespace Shopping_List.Models
{
    public class SortingOption
    {
        public int OptionId { get; set; }
        public string OptionName { get; set; }

        public SortingOption(int optionId, string optionName)
        {
            OptionId = optionId;
            OptionName = optionName;
        }
    }
}
