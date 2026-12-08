SELECT machine_id,
       ROUND(AVG(minutes), 3) AS avg_minutes
FROM (
  SELECT machine_id,
         process_ref,
         (julianday(MAX(CASE WHEN phase = 'end' THEN stamp END))
          - julianday(MAX(CASE WHEN phase = 'start' THEN stamp END))) * 1440.0 AS minutes
  FROM press_log
  GROUP BY machine_id, process_ref
) per_process
GROUP BY machine_id
ORDER BY machine_id;
