SELECT n.delegate_name AS north_name,
       s.delegate_name AS south_name,
       r.delegate_name AS reserve_name
FROM north_delegates n
JOIN south_delegates s ON s.entry_id = n.entry_id
JOIN reserve_delegates r ON r.entry_id = n.entry_id
WHERE n.delegate_name <> s.delegate_name
  AND n.delegate_name <> r.delegate_name
  AND s.delegate_name <> r.delegate_name
ORDER BY north_name, south_name, reserve_name;
