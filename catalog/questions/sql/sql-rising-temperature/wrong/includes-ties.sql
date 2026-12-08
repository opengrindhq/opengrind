SELECT today.read_on AS warm_day
FROM greenhouse_readings AS today
JOIN greenhouse_readings AS prev
  ON prev.read_on = date(today.read_on, '-1 day')
WHERE today.degrees >= prev.degrees
ORDER BY warm_day;
