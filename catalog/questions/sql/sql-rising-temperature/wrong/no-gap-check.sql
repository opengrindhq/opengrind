WITH stepped AS (
  SELECT read_on,
         degrees,
         LAG(degrees) OVER (ORDER BY read_on) AS prev_degrees
  FROM greenhouse_readings
)
SELECT read_on AS warm_day
FROM stepped
WHERE degrees > prev_degrees
ORDER BY warm_day;
