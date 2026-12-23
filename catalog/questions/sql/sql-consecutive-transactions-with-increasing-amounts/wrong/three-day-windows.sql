WITH daily AS (
  SELECT member_code, paid_on AS day, SUM(amount) AS total
  FROM studio_payments
  GROUP BY member_code, paid_on
)
SELECT a.member_code, a.day AS run_start, c.day AS run_end
FROM daily AS a
JOIN daily AS b
  ON b.member_code = a.member_code AND b.day = date(a.day, '+1 day') AND b.total > a.total
JOIN daily AS c
  ON c.member_code = b.member_code AND c.day = date(b.day, '+1 day') AND c.total > b.total
ORDER BY a.member_code, run_start;
