SELECT pupil_id, MIN(class_id) AS class_id, MAX(mark) AS mark
FROM pupil_marks
WHERE mark IS NOT NULL
GROUP BY pupil_id
ORDER BY pupil_id;
