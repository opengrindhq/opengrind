WITH marked AS (
  SELECT log_id,
         CASE WHEN log_id - LAG(log_id) OVER (ORDER BY log_id) > 2 THEN 1 ELSE 0 END AS new_run
  FROM logged_ids
),
grouped AS (
  SELECT log_id,
         SUM(new_run) OVER (ORDER BY log_id ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW) AS grp
  FROM marked
)
SELECT MIN(log_id) AS range_start,
       MAX(log_id) AS range_end
FROM grouped
GROUP BY grp
ORDER BY range_start;
