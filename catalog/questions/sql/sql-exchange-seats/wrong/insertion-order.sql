WITH paired AS (
  SELECT seat_no,
         singer,
         LEAD(singer) OVER (ORDER BY row_key) AS next_singer,
         LAG(singer) OVER (ORDER BY row_key) AS prev_singer
  FROM choir_seats
)
SELECT seat_no,
       CASE
         WHEN seat_no % 2 = 1 THEN COALESCE(next_singer, singer)
         ELSE prev_singer
       END AS singer
FROM paired
ORDER BY seat_no;
