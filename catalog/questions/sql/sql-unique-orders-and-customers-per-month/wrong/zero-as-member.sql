SELECT strftime('%Y-%m', booked_on) AS month,
       SUM(CASE WHEN fee_paid > 15.00 THEN 1 ELSE 0 END) AS qualifying_bookings,
       COUNT(DISTINCT CASE WHEN fee_paid > 15.00 THEN member_ref ELSE 0 END) AS distinct_members
FROM studio_bookings
GROUP BY strftime('%Y-%m', booked_on)
ORDER BY month;
