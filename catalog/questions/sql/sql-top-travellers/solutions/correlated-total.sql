SELECT h.holder_name AS holder_name,
       (SELECT COALESCE(SUM(j.km), 0)
        FROM journeys j
        WHERE j.holder_id = h.holder_id) AS total_km
FROM pass_holders h
ORDER BY total_km DESC, h.holder_name ASC;
