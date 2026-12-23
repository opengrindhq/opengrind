WITH bounds AS (
  SELECT exam_code, MAX(mark) AS top_mark, MIN(mark) AS low_mark
  FROM sittings
  GROUP BY exam_code
),
flagged AS (
  SELECT DISTINCT pupil_id
  FROM sittings
  WHERE mark IN (SELECT top_mark FROM bounds)
     OR mark IN (SELECT low_mark FROM bounds)
)
SELECT p.pupil_name
FROM pupils p
WHERE EXISTS (SELECT 1 FROM sittings s WHERE s.pupil_id = p.pupil_id)
  AND NOT EXISTS (SELECT 1 FROM flagged f WHERE f.pupil_id = p.pupil_id);
