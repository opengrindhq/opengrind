SELECT baker_id, baker_name
FROM bakers
WHERE annual_pay < 30000
  AND lead_baker_id NOT IN (SELECT baker_id FROM bakers)
ORDER BY baker_id;
