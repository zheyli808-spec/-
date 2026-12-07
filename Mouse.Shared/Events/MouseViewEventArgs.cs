using System;
using Mouse.Shared.DTO;

namespace Mouse.Shared.Events
{
    public class MouseViewEventArgs : EventArgs
    {
        public MouseDto Mouse { get; set; }

        public int ID { get; set; }

        public string Color { get; set; }
    }
}