A ferry company keeps one row for each booking. Each row of `ferry_bookings` is one booking made by one passenger. `passenger_id` is the passenger who made it. `booked_on` is the day the booking was made, as text such as '2026-02-03'. `fare` is the price paid. No column is ever NULL. A passenger can have many bookings, one booking, or none. Several bookings can share a day.

For each passenger, find their three most recent bookings. The most recent booking is the one with the latest `booked_on`. When two bookings of one passenger share a day, the one with the higher `booking_id` is the more recent. If a passenger has fewer than three bookings, return all of them. A passenger with no bookings does not appear. Every booking appears at most once.

## Output

Three columns: `passenger_id`, `booking_id`, `booked_on`. One row for each booking that is kept. Order the rows by `passenger_id` ascending, then by `booked_on` descending, then by `booking_id` descending.
