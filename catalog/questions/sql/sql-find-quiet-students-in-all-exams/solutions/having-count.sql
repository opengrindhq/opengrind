WITH bounds AS (
  SELECT exam_code, MAX(mark) AS top_mark, MIN(mark) AS low_mark
  FROM sittings
  GROUP BY exam_code
)
SELECT p.pupil_name
FROM pupils p
JOIN sittings s ON s.pupil_id = p.pupil_id
JOIN bounds b ON b.exam_code = s.exam_code
GROUP BY p.pupil_id, p.pupil_name
HAVING SUM(CASE WHEN s.mark = b.top_mark OR s.mark = b.low_mark THEN 1 ELSE 0 END) = 0;
