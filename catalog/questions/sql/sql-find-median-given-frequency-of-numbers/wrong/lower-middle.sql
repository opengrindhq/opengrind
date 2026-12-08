WITH groups AS (
  SELECT fare_pence,
         SUM(riders) OVER (ORDER BY fare_pence ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW) AS riders_up_to
  FROM ferry_tallies
  WHERE riders > 0
),
pos AS (
  SELECT (SUM(riders) + 1) / 2 AS low_pos
  FROM ferry_tallies
  WHERE riders > 0
)
SELECT ROUND(MIN(g.fare_pence), 1) AS median_fare
FROM groups g, pos
WHERE g.riders_up_to >= pos.low_pos;
