WITH counts AS (
  SELECT buyer, COUNT(DISTINCT picked_on) AS pickup_count
  FROM bakery_pickups
  GROUP BY buyer
)
SELECT buyer, pickup_count
FROM counts
WHERE pickup_count = (SELECT MAX(pickup_count) FROM counts);
