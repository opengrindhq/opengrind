WITH paired AS (
  SELECT s.machine_id AS machine_id,
         (strftime('%s', e.stamp) - strftime('%s', s.stamp)) / 60.0 AS minutes
  FROM press_log s
  JOIN press_log e
    ON e.process_ref = s.process_ref
   AND e.machine_id = s.machine_id
   AND e.phase = 'end'
  WHERE s.phase = 'start'
)
SELECT machine_id,
       ROUND(AVG(minutes), 3) AS avg_minutes
FROM paired
GROUP BY machine_id
ORDER BY machine_id;
