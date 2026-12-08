SELECT visitor_no
FROM (
  SELECT visitor_no, played_on
  FROM audio_plays
  GROUP BY visitor_no, played_on
  HAVING COUNT(DISTINCT stop_code) > 1
)
GROUP BY visitor_no
ORDER BY visitor_no;
