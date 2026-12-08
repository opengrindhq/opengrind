SELECT c.check_id,
       c.left_station,
       c.op,
       c.right_station,
       iif((c.op = '>' AND l.bikes > r.bikes)
        OR (c.op = '<' AND l.bikes < r.bikes)
        OR (c.op = '=' AND l.bikes = r.bikes), 'true', 'false') AS holds
FROM checks c
JOIN stations l ON l.station_name = c.left_station
JOIN stations r ON r.station_name = c.right_station
ORDER BY c.check_id;
