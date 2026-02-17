using System;

namespace โปรแกรมบันท_กการจองห้องประชุม
{
    internal class Booking
    {
        public int BookingID { get; set; }
        public string RoomName { get; set; } = string.Empty;
        public string BookerName { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public string Purpose { get; set; } = string.Empty;

        public override string ToString()
        {
            return $"{BookingID}: {RoomName} | {BookerName} | {Date:yyyy-MM-dd} {StartTime:hh\\:mm}-{EndTime:hh\\:mm} | {Purpose}";
        }
    }
}
