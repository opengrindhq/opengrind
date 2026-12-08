WITH r AS (
  SELECT seat_no, is_free,
         ROW_NUMBER() OVER (ORDER BY seat_no) AS pos
  FROM ferry_seats
)
SELECT a.seat_no
FROM r a
WHERE a.is_free = 1
  AND (EXISTS (SELECT 1 FROM r b WHERE b.pos = a.pos + 1 AND b.is_free = 1)
    OR EXISTS (SELECT 1 FROM r b WHERE b.pos = a.pos - 1 AND b.is_free = 1))
ORDER BY a.seat_no;
