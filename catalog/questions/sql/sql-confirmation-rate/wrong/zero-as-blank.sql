SELECT m.musician_id AS musician_id,
       m.stage_name AS stage_name,
       ROUND(NULLIF(SUM(CASE WHEN h.outcome = 'confirmed' THEN 1 ELSE 0 END), 0) * 1.0 / COUNT(h.request_id), 2) AS confirmed_share
FROM musicians m
JOIN hold_requests h ON h.musician_id = m.musician_id
GROUP BY m.musician_id, m.stage_name
ORDER BY m.musician_id;
