WITH ranked AS (
  SELECT passenger_id, booking_id, booked_on,
         ROW_NUMBER() OVER (
           PARTITION BY passenger_id
           ORDER BY booked_on DESC, booking_id DESC) AS newest
  FROM ferry_bookings
)
SELECT passenger_id, booking_id, booked_on
FROM ranked
WHERE newest <= 3
ORDER BY passenger_id, booked_on DESC, booking_id DESC;
