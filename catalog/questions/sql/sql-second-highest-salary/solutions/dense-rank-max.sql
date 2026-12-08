SELECT MAX(place_rate) AS second_rate
FROM (
  SELECT hourly_rate AS place_rate,
         DENSE_RANK() OVER (ORDER BY hourly_rate DESC) AS place
  FROM deckhands
) ranked
WHERE place = 2;
