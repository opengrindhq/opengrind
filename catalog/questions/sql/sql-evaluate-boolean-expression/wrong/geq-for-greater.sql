SELECT c.check_id,
       c.left_station,
       c.op,
       c.right_station,
       CASE c.op
         WHEN '>' THEN CASE WHEN l.bikes >= r.bikes THEN 'true' ELSE 'false' END
         WHEN '<' THEN CASE WHEN l.bikes < r.bikes THEN 'true' ELSE 'false' END
         WHEN '=' THEN CASE WHEN l.bikes = r.bikes THEN 'true' ELSE 'false' END
       END AS holds
FROM checks c
JOIN stations l ON l.station_name = c.left_station
JOIN stations r ON r.station_name = c.right_station
ORDER BY c.check_id;
