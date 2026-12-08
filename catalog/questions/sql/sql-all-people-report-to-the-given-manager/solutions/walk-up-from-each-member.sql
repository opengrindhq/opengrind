WITH RECURSIVE chain(start_id, cur_id) AS (
  SELECT staff_id, reports_to
  FROM clinic_staff
  WHERE staff_id <> 1
  UNION
  SELECT chain.start_id, s.reports_to
  FROM chain
  JOIN clinic_staff s ON s.staff_id = chain.cur_id
  WHERE chain.cur_id <> 1
)
SELECT s.staff_id AS id, s.full_name AS name
FROM chain
JOIN clinic_staff s ON s.staff_id = chain.start_id
WHERE chain.cur_id = 1
ORDER BY s.staff_id;
