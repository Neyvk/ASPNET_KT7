using ASPNET_KT7.Models;
using BookingApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace ASPNET_KT7.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookingsController : ControllerBase
    {
        private static List<Booking> bookings = new();

        [HttpPost]
        public ActionResult Create(Booking booking)
        {
            bool isBusy = bookings.Any(b =>
                b.ResourceName == booking.ResourceName &&
                b.BookingDate == booking.BookingDate &&
                b.BookingTime == booking.BookingTime);

            if (isBusy)
            {
                return BadRequest("Ресурс уже забронирован.");
            }

            booking.Id = bookings.Count + 1;
            bookings.Add(booking);

            return Ok(booking);
        }

        [HttpGet("available")]
        public ActionResult GetAvailable(DateOnly bookingDate,TimeOnly bookingTime)
        {
            var resources = new List<string>
            {
                "Самолёт",
                "Столик",
                "Отель",
            };

            var busyResources = bookings
                .Where(b =>
                    b.BookingDate == bookingDate &&
                    b.BookingTime == bookingTime)
                .Select(b => b.ResourceName);

            var availableResources = resources.Except(busyResources);

            return Ok(availableResources);
        }

        [HttpPut("{id}")]
        public ActionResult Update(int id, Booking updatedBooking)
        {
            var booking = bookings.FirstOrDefault(x => x.Id == id);

            if (booking == null)
                return NotFound();

            booking.BookingDate = updatedBooking.BookingDate;
            booking.BookingTime = updatedBooking.BookingTime;

            return Ok(booking);
        }

        [HttpDelete("{id}")]
        public ActionResult Cancel(int id)
        {
            var booking = bookings.FirstOrDefault(x => x.Id == id);

            if (booking == null)
                return NotFound();

            bookings.Remove(booking);

            return NoContent();
        }
    }
}