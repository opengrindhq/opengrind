SELECT c.sailed_on AS sailed_on,
       ROUND(SUM(CASE WHEN c.cancelled_by IS NOT NULL THEN 1 ELSE 0 END) * 1.0 / COUNT(*), 4) AS cancelled_share
FROM crossings c
WHERE c.sailed_on BETWEEN '2026-02-01' AND '2026-02-28'
  AND c.passenger_id NOT IN (SELECT person_id FROM people WHERE barred = 1)
  AND c.skipper_id NOT IN (SELECT person_id FROM people WHERE barred = 1)
GROUP BY c.sailed_on
ORDER BY c.sailed_on;
