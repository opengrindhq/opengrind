SELECT buyer, pickup_count
FROM (
  SELECT buyer,
         COUNT(*) AS pickup_count,
         RANK() OVER (ORDER BY COUNT(*) DESC) AS place
  FROM bakery_pickups
  GROUP BY buyer
) ranked
WHERE place = 1;
