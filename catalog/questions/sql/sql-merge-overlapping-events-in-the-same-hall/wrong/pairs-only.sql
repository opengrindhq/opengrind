SELECT DISTINCT a.hall_code, MIN(b.starts_at) AS merged_start, MAX(b.ends_at) AS merged_end
FROM hall_bookings a
JOIN hall_bookings b
  ON b.hall_code = a.hall_code
 AND b.starts_at < a.ends_at
 AND a.starts_at < b.ends_at
GROUP BY a.booking_id, a.hall_code
ORDER BY a.hall_code, merged_start;
