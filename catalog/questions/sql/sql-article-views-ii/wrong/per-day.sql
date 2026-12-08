SELECT visitor_no
FROM audio_plays
GROUP BY visitor_no, played_on
HAVING COUNT(DISTINCT stop_code) > 1
ORDER BY visitor_no;
