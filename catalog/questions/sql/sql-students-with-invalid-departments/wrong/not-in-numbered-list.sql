SELECT pupil_id, full_name
FROM pupils
WHERE group_id NOT IN (
  SELECT group_id FROM course_groups WHERE group_id IS NOT NULL
);
