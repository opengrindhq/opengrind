SELECT s.seat_no AS seat_no, t.singer AS singer
FROM choir_seats s
JOIN choir_seats t
  ON t.seat_no = CASE WHEN s.seat_no % 2 = 1 THEN s.seat_no + 1 ELSE s.seat_no - 1 END
ORDER BY s.seat_no;
