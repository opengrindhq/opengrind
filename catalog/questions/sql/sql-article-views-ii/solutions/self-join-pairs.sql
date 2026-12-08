SELECT DISTINCT a.visitor_no
FROM audio_plays a
JOIN audio_plays b
  ON b.visitor_no = a.visitor_no
 AND b.played_on = a.played_on
 AND b.stop_code <> a.stop_code
ORDER BY a.visitor_no;
