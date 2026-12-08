WITH ranked AS (
  SELECT passenger_id, booking_id, booked_on,
         RANK() OVER (PARTITION BY passenger_id ORDER BY booked_on DESC) AS place
  FROM ferry_bookings
)
SELECT passenger_id, booking_id, booked_on
FROM ranked
WHERE place <= 3
ORDER BY passenger_id, booked_on DESC, booking_id DESC;
