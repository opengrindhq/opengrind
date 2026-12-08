SELECT p.machine_id AS machine_id,
       ROUND(AVG(p.minutes), 3) AS avg_minutes
FROM (
  SELECT s.machine_id AS machine_id,
         (julianday(e.stamp) - julianday(s.stamp)) * 1440.0 AS minutes
  FROM press_log s
  JOIN press_log e
    ON e.process_ref = s.process_ref
   AND e.machine_id = s.machine_id
   AND e.phase = 'end'
  WHERE s.phase = 'start'
) p
WHERE p.machine_id IN (
  SELECT machine_id FROM press_log GROUP BY machine_id HAVING COUNT(*) > 2
)
GROUP BY p.machine_id
ORDER BY p.machine_id;
