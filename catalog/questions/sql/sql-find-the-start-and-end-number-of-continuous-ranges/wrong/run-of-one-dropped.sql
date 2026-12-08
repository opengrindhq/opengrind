SELECT MIN(log_id) AS range_start,
       MAX(log_id) AS range_end
FROM (
  SELECT log_id,
         log_id - ROW_NUMBER() OVER (ORDER BY log_id) AS grp
  FROM logged_ids
) t
GROUP BY grp
HAVING COUNT(*) > 1
ORDER BY range_start;
