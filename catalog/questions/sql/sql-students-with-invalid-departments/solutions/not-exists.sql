SELECT p.pupil_id, p.full_name
FROM pupils p
WHERE p.group_id IS NOT NULL
  AND NOT EXISTS (
    SELECT 1 FROM course_groups g
    WHERE g.group_id = p.group_id
  );
