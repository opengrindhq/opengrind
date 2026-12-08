SELECT ROUND(MIN(SQRT((a.east_m - b.east_m) * (a.east_m - b.east_m) + (a.north_m - b.north_m) * (a.north_m - b.north_m))), 2) AS shortest_distance
FROM field_stakes a
JOIN field_stakes b ON a.stake_id < b.stake_id
WHERE a.north_m <> b.north_m;
