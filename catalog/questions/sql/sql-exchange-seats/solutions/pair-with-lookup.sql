SELECT s.seat_no AS seat_no,
       COALESCE(
         (SELECT t.singer
          FROM choir_seats t
          WHERE t.seat_no = CASE WHEN s.seat_no % 2 = 1 THEN s.seat_no + 1 ELSE s.seat_no - 1 END),
         s.singer) AS singer
FROM choir_seats s
ORDER BY s.seat_no;
