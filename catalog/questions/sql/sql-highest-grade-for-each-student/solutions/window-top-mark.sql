SELECT pupil_id, class_id, mark
FROM (
  SELECT pupil_id, class_id, mark,
         ROW_NUMBER() OVER (PARTITION BY pupil_id ORDER BY mark DESC, class_id ASC) AS rn
  FROM pupil_marks
  WHERE mark IS NOT NULL
)
WHERE rn = 1
ORDER BY pupil_id;
