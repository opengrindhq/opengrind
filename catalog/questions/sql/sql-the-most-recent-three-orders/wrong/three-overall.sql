SELECT passenger_id, booking_id, booked_on
FROM (
  SELECT passenger_id, booking_id, booked_on
  FROM ferry_bookings
  ORDER BY booked_on DESC, booking_id DESC
  LIMIT 3
) AS newest_overall
ORDER BY passenger_id, booked_on DESC, booking_id DESC;
