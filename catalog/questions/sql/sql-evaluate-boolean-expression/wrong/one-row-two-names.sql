SELECT c.check_id,
       c.left_station,
       c.op,
       c.right_station,
       CASE c.op
         WHEN '>' THEN CASE WHEN s.bikes > s.bikes THEN 'true' ELSE 'false' END
         WHEN '<' THEN CASE WHEN s.bikes < s.bikes THEN 'true' ELSE 'false' END
         WHEN '=' THEN CASE WHEN s.bikes = s.bikes THEN 'true' ELSE 'false' END
       END AS holds
FROM checks c
JOIN stations s ON s.station_name = c.left_station
               AND s.station_name = c.right_station
ORDER BY c.check_id;
