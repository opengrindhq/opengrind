WITH RECURSIVE under_head(staff_id) AS (
  SELECT staff_id
  FROM clinic_staff
  WHERE reports_to = 1 AND staff_id <> 1
  UNION
  SELECT s.staff_id
  FROM clinic_staff s
  JOIN under_head u ON s.reports_to = u.staff_id
)
SELECT s.staff_id AS id, s.full_name AS name
FROM clinic_staff s
JOIN under_head u ON u.staff_id = s.staff_id
ORDER BY s.staff_id;
