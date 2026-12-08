SELECT machine_id,
       ROUND((julianday(MAX(stamp)) - julianday(MIN(stamp))) * 1440.0, 3) AS avg_minutes
FROM press_log
GROUP BY machine_id
ORDER BY machine_id;
