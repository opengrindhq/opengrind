SELECT pupil_id, class_id, mark
FROM (
  SELECT pupil_id, class_id, mark,
         RANK() OVER (PARTITION BY pupil_id ORDER BY mark DESC) AS rk
  FROM pupil_marks
  WHERE mark IS NOT NULL
)
WHERE rk = 1
ORDER BY pupil_id;
