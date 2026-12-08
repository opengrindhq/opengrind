SELECT buyer, COUNT(*) AS pickup_count
FROM bakery_pickups
GROUP BY buyer
ORDER BY pickup_count DESC
LIMIT 1;
