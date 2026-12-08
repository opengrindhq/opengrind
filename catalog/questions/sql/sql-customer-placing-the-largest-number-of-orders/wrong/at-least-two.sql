SELECT buyer, COUNT(*) AS pickup_count
FROM bakery_pickups
GROUP BY buyer
HAVING COUNT(*) > 1
  AND COUNT(*) = (SELECT MAX(c) FROM (SELECT COUNT(*) AS c FROM bakery_pickups GROUP BY buyer));
