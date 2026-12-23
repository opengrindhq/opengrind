WITH bounds AS (
  SELECT exam_code, MAX(mark) AS top_mark, MIN(mark) AS low_mark
  FROM sittings
  GROUP BY exam_code
)
SELECT p.pupil_name
FROM pupils p
JOIN sittings s ON s.pupil_id = p.pupil_id
JOIN bounds b ON b.exam_code = s.exam_code
WHERE s.mark < b.top_mark AND s.mark > b.low_mark
GROUP BY p.pupil_id, p.pupil_name;
