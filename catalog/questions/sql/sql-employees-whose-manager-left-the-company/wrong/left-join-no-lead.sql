SELECT b.baker_id, b.baker_name
FROM bakers AS b
LEFT JOIN bakers AS m ON m.baker_id = b.lead_baker_id
WHERE b.annual_pay < 30000
  AND m.baker_id IS NULL
ORDER BY b.baker_id;
