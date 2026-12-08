SELECT DISTINCT passengers
FROM (
  SELECT passengers,
         COUNT(*) OVER (PARTITION BY passengers ORDER BY head_id ROWS BETWEEN 2 PRECEDING AND CURRENT ROW) AS in_row
  FROM ferry_headcounts
)
WHERE in_row >= 3;
