SELECT n.delegate_name AS north_name,
       s.delegate_name AS south_name,
       r.delegate_name AS reserve_name
FROM north_delegates n
JOIN south_delegates s
  ON n.delegate_name <> s.delegate_name
JOIN reserve_delegates r
  ON n.delegate_name <> r.delegate_name
 AND s.delegate_name <> r.delegate_name
ORDER BY north_name, south_name, reserve_name;
