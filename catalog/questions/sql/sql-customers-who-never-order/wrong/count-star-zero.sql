SELECT r.rider_name
FROM riders r
LEFT JOIN rentals t ON t.rider_id = r.rider_id
GROUP BY r.rider_id, r.rider_name
HAVING COUNT(*) = 0;
