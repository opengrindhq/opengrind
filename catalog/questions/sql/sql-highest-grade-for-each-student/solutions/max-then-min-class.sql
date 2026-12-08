SELECT m.pupil_id AS pupil_id,
       MIN(m.class_id) AS class_id,
       t.top_mark AS mark
FROM pupil_marks m
JOIN (
  SELECT pupil_id, MAX(mark) AS top_mark
  FROM pupil_marks
  GROUP BY pupil_id
) t ON t.pupil_id = m.pupil_id AND m.mark = t.top_mark
GROUP BY m.pupil_id, t.top_mark
ORDER BY m.pupil_id;
