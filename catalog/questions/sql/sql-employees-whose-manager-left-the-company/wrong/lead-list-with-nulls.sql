SELECT baker_id, baker_name
FROM bakers
WHERE annual_pay < 30000
  AND baker_id NOT IN (SELECT lead_baker_id FROM bakers)
ORDER BY baker_id;
