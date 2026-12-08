SELECT h.holder_name AS holder_name,
       COALESCE(SUM(j.km), 0) AS total_km
FROM pass_holders h
LEFT JOIN journeys j ON j.holder_id = h.holder_id
GROUP BY h.holder_id, h.holder_name
ORDER BY total_km DESC, h.holder_name ASC;
