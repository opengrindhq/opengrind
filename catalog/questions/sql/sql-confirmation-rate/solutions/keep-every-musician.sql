SELECT m.musician_id AS musician_id,
       m.stage_name AS stage_name,
       CASE WHEN COUNT(h.request_id) = 0 THEN 0
            ELSE ROUND(1.0 * SUM(CASE WHEN h.outcome = 'confirmed' THEN 1 ELSE 0 END) / COUNT(h.request_id), 2)
       END AS confirmed_share
FROM musicians m
LEFT JOIN hold_requests h ON h.musician_id = m.musician_id
GROUP BY m.musician_id, m.stage_name
ORDER BY m.musician_id;
