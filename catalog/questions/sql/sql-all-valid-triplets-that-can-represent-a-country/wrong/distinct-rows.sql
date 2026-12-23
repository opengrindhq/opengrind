SELECT DISTINCT n.delegate_name AS north_name,
       s.delegate_name AS south_name,
       r.delegate_name AS reserve_name
FROM north_delegates n
CROSS JOIN south_delegates s
CROSS JOIN reserve_delegates r
WHERE n.delegate_name <> s.delegate_name
  AND n.delegate_name <> r.delegate_name
  AND s.delegate_name <> r.delegate_name
ORDER BY north_name, south_name, reserve_name;
