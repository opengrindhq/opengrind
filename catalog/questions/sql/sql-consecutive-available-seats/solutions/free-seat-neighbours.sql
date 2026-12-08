WITH free AS (
  SELECT seat_no FROM ferry_seats WHERE is_free = 1
),
linked AS (
  SELECT seat_no,
         LAG(seat_no) OVER (ORDER BY seat_no) AS prev_free,
         LEAD(seat_no) OVER (ORDER BY seat_no) AS next_free
  FROM free
)
SELECT seat_no
FROM linked
WHERE seat_no - prev_free = 1 OR next_free - seat_no = 1
ORDER BY seat_no;
