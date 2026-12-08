WITH ranked AS (
  SELECT passenger_id, booking_id, booked_on,
         ROW_NUMBER() OVER (
           PARTITION BY passenger_id
           ORDER BY booked_on DESC, booking_id DESC) AS newest
  FROM ferry_bookings
),
busy AS (
  SELECT passenger_id
  FROM ferry_bookings
  GROUP BY passenger_id
  HAVING COUNT(*) >= 3
)
SELECT r.passenger_id, r.booking_id, r.booked_on
FROM ranked r
JOIN busy b ON b.passenger_id = r.passenger_id
WHERE r.newest <= 3
ORDER BY r.passenger_id, r.booked_on DESC, r.booking_id DESC;
