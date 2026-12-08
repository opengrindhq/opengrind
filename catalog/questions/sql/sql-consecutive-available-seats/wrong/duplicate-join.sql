SELECT a.seat_no
FROM ferry_seats a
JOIN ferry_seats b
  ON b.is_free = 1
  AND (b.seat_no = a.seat_no + 1 OR b.seat_no = a.seat_no - 1)
WHERE a.is_free = 1
ORDER BY a.seat_no;
