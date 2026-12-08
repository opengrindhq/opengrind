WITH months AS (
  SELECT DISTINCT strftime('%Y-%m', booked_on) AS month
  FROM studio_bookings
),
passing AS (
  SELECT strftime('%Y-%m', booked_on) AS month, member_ref
  FROM studio_bookings
  WHERE fee_paid > 15.00
)
SELECT m.month AS month,
       COUNT(p.member_ref) AS qualifying_bookings,
       COUNT(DISTINCT p.member_ref) AS distinct_members
FROM months m
LEFT JOIN passing p ON p.month = m.month
GROUP BY m.month
ORDER BY m.month;
