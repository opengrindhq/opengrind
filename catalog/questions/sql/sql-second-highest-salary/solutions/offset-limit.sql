SELECT (SELECT DISTINCT hourly_rate FROM deckhands ORDER BY hourly_rate DESC LIMIT 1 OFFSET 1) AS second_rate;
