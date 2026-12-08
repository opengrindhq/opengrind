WITH marked AS (
  SELECT booking_id, hall_code, starts_at, ends_at,
         MAX(ends_at) OVER (PARTITION BY hall_code ORDER BY starts_at, booking_id ROWS BETWEEN UNBOUNDED PRECEDING AND 1 PRECEDING) AS reach
  FROM hall_bookings
),
flagged AS (
  SELECT booking_id, hall_code, starts_at, ends_at,
         CASE WHEN reach IS NULL OR starts_at >= reach THEN 1 ELSE 0 END AS is_new
  FROM marked
),
grouped AS (
  SELECT hall_code, starts_at, ends_at,
         SUM(is_new) OVER (PARTITION BY hall_code ORDER BY starts_at, booking_id ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW) AS grp
  FROM flagged
)
SELECT hall_code, MIN(starts_at) AS merged_start, MAX(ends_at) AS merged_end
FROM grouped
GROUP BY hall_code, grp
ORDER BY hall_code, merged_start;
