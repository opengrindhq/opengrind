A ferry company keeps one row in `ferry_bookings` for each booking. `booking_id` is unique. `passenger_id` is the passenger who made it. `booked_on` is the day it was made, as text such as '2026-02-03'. `fare` is the price paid. No column is ever NULL.

For each passenger, return their three most recent bookings:

- A booking with a later `booked_on` is more recent. The ids don't always follow the days.
- When two bookings of one passenger share a day, the one with the higher `booking_id` is more recent.
- A passenger with fewer than three bookings keeps all of them.

## Output

Three columns, in this order: `passenger_id`, `booking_id` and `booked_on`. Order the rows by `passenger_id` ascending, then `booked_on` descending, then `booking_id` descending.
