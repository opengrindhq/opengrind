WITH low_paid AS (
  SELECT baker_id, baker_name, lead_baker_id
  FROM bakers
  WHERE annual_pay < 30000
)
SELECT b.baker_id, b.baker_name
FROM low_paid AS b
WHERE b.lead_baker_id IS NOT NULL
  AND NOT EXISTS (SELECT 1 FROM low_paid AS m WHERE m.baker_id = b.lead_baker_id)
ORDER BY b.baker_id;
