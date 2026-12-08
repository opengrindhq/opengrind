SELECT today.read_on AS warm_day
FROM greenhouse_readings AS today
JOIN greenhouse_readings AS prev
  ON prev.reading_id = today.reading_id - 1
WHERE today.degrees > prev.degrees
ORDER BY warm_day;
