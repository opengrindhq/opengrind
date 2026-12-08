WITH ranked AS (
  SELECT s.pupil_id,
         ROW_NUMBER() OVER (PARTITION BY s.exam_code ORDER BY s.mark DESC, s.sitting_id) AS top_pos,
         ROW_NUMBER() OVER (PARTITION BY s.exam_code ORDER BY s.mark ASC, s.sitting_id) AS low_pos
  FROM sittings s
),
flagged AS (
  SELECT DISTINCT pupil_id FROM ranked WHERE top_pos = 1 OR low_pos = 1
)
SELECT p.pupil_name
FROM pupils p
WHERE EXISTS (SELECT 1 FROM sittings s WHERE s.pupil_id = p.pupil_id)
  AND NOT EXISTS (SELECT 1 FROM flagged f WHERE f.pupil_id = p.pupil_id);
