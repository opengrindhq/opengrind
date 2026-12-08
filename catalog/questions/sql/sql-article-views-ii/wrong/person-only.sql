SELECT visitor_no
FROM audio_plays
GROUP BY visitor_no
HAVING COUNT(DISTINCT stop_code) > 1
ORDER BY visitor_no;
