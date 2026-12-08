SELECT DISTINCT hourly_rate AS second_rate
FROM deckhands
ORDER BY hourly_rate DESC
LIMIT 1 OFFSET 1;
