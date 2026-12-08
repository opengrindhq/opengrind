SELECT DISTINCT visitor_no
FROM audio_plays
GROUP BY visitor_no, played_on
HAVING COUNT(*) > 1
ORDER BY visitor_no;
