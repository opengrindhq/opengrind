SELECT strftime('%Y-%m', booked_on) AS month,
       COUNT(*) AS qualifying_bookings,
       COUNT(DISTINCT member_ref) AS distinct_members
FROM studio_bookings
WHERE fee_paid > 15.00
GROUP BY strftime('%Y-%m', booked_on)
ORDER BY month;
