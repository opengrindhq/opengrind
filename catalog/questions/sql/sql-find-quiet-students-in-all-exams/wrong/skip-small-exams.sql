WITH bounds AS (
  SELECT exam_code, MAX(mark) AS top_mark, MIN(mark) AS low_mark
  FROM sittings
  GROUP BY exam_code
  HAVING COUNT(*) >= 3
),
flagged AS (
  SELECT DISTINCT s.pupil_id
  FROM sittings s
  JOIN bounds b ON b.exam_code = s.exam_code
  WHERE s.mark = b.top_mark OR s.mark = b.low_mark
)
SELECT p.pupil_name
FROM pupils p
WHERE EXISTS (SELECT 1 FROM sittings s WHERE s.pupil_id = p.pupil_id)
  AND NOT EXISTS (SELECT 1 FROM flagged f WHERE f.pupil_id = p.pupil_id);
