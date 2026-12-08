WITH ranked AS (
  SELECT fare_pence,
         ROW_NUMBER() OVER (ORDER BY fare_pence) AS rn,
         COUNT(*) OVER () AS cnt
  FROM ferry_tallies
)
SELECT ROUND(AVG(fare_pence), 1) AS median_fare
FROM ranked
WHERE rn IN ((cnt + 1) / 2, (cnt + 2) / 2);
