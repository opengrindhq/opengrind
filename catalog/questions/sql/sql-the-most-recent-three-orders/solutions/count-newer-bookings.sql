SELECT b.passenger_id, b.booking_id, b.booked_on
FROM ferry_bookings b
WHERE (
  SELECT COUNT(*)
  FROM ferry_bookings n
  WHERE n.passenger_id = b.passenger_id
    AND (n.booked_on > b.booked_on
         OR (n.booked_on = b.booked_on AND n.booking_id > b.booking_id))
) < 3
ORDER BY b.passenger_id, b.booked_on DESC, b.booking_id DESC;
