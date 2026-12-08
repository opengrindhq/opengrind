SELECT n.delegate_name AS north_name,
       s.delegate_name AS south_name,
       r.delegate_name AS reserve_name
FROM north_delegates n
CROSS JOIN south_delegates s
CROSS JOIN reserve_delegates r
WHERE lower(trim(n.delegate_name)) <> lower(trim(s.delegate_name))
  AND lower(trim(n.delegate_name)) <> lower(trim(r.delegate_name))
  AND lower(trim(s.delegate_name)) <> lower(trim(r.delegate_name))
ORDER BY north_name, south_name, reserve_name;
