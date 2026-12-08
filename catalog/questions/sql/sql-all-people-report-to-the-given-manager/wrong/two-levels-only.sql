SELECT staff_id AS id, full_name AS name
FROM clinic_staff
WHERE staff_id <> 1
  AND (reports_to = 1
       OR reports_to IN (SELECT staff_id FROM clinic_staff WHERE reports_to = 1 AND staff_id <> 1))
ORDER BY staff_id;
