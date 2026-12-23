WITH in_order AS (
  SELECT machine_id,
         phase,
         stamp,
         LEAD(stamp) OVER (PARTITION BY machine_id ORDER BY stamp) AS next_stamp
  FROM press_log
)
SELECT machine_id,
       ROUND(AVG((julianday(next_stamp) - julianday(stamp)) * 1440.0), 3) AS avg_minutes
FROM in_order
WHERE phase = 'start'
GROUP BY machine_id
ORDER BY machine_id;
