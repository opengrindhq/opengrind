SELECT p.pupil_id, p.full_name
FROM pupils p
LEFT JOIN course_groups g ON g.group_id = p.group_id
WHERE g.group_id IS NULL
  AND p.group_id IS NOT NULL;
