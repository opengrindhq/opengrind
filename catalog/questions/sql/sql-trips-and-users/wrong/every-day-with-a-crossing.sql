SELECT c.sailed_on AS sailed_on,
       ROUND(COALESCE(
         SUM(CASE WHEN p.barred = 0 AND s.barred = 0 AND c.cancelled_by IS NOT NULL THEN 1 END) * 1.0
         / NULLIF(SUM(CASE WHEN p.barred = 0 AND s.barred = 0 THEN 1 END), 0), 0), 4) AS cancelled_share
FROM crossings c
JOIN people p ON p.person_id = c.passenger_id
JOIN people s ON s.person_id = c.skipper_id
WHERE c.sailed_on BETWEEN '2026-02-01' AND '2026-02-28'
GROUP BY c.sailed_on
ORDER BY c.sailed_on;
