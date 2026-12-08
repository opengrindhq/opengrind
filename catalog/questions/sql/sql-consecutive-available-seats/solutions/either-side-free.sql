SELECT s.seat_no
FROM ferry_seats s
WHERE s.is_free = 1
  AND (EXISTS (SELECT 1 FROM ferry_seats n WHERE n.seat_no = s.seat_no + 1 AND n.is_free = 1)
    OR EXISTS (SELECT 1 FROM ferry_seats p WHERE p.seat_no = s.seat_no - 1 AND p.is_free = 1))
ORDER BY s.seat_no;
