SELECT c.sailed_on AS sailed_on,
       ROUND(SUM(CASE WHEN c.cancelled_by IS NOT NULL THEN 1 ELSE 0 END) * 1.0 / COUNT(*), 4) AS cancelled_share
FROM crossings c
JOIN people p ON p.person_id = c.passenger_id AND p.barred = 0
JOIN people s ON s.person_id = c.skipper_id AND s.barred = 0
WHERE c.sailed_on BETWEEN '2026-02-01' AND '2026-02-28'
GROUP BY c.sailed_on
ORDER BY c.sailed_on;
