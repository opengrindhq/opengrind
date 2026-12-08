WITH stepped AS (
  SELECT read_on,
         degrees,
         LAG(read_on) OVER (ORDER BY read_on) AS prev_day,
         LAG(degrees) OVER (ORDER BY read_on) AS prev_degrees
  FROM greenhouse_readings
)
SELECT read_on AS warm_day
FROM stepped
WHERE prev_day = date(read_on, '-1 day')
  AND degrees > prev_degrees
ORDER BY warm_day;
