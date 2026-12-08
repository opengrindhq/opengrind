SELECT staff_id AS id, full_name AS name
FROM clinic_staff
WHERE reports_to IS NOT NULL
  AND reports_to <> staff_id
ORDER BY staff_id;
