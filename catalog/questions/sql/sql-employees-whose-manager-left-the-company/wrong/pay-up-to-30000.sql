SELECT b.baker_id, b.baker_name
FROM bakers AS b
WHERE b.annual_pay <= 30000
  AND b.lead_baker_id IS NOT NULL
  AND NOT EXISTS (SELECT 1 FROM bakers AS m WHERE m.baker_id = b.lead_baker_id)
ORDER BY b.baker_id;
