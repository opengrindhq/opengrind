WITH stretches AS (
  SELECT passengers,
         head_id - ROW_NUMBER() OVER (PARTITION BY passengers ORDER BY head_id) AS stretch
  FROM ferry_headcounts
)
SELECT DISTINCT passengers
FROM stretches
GROUP BY passengers, stretch
HAVING COUNT(*) >= 3;
