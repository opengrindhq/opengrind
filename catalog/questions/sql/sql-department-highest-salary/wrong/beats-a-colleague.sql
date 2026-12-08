SELECT w.ward_name AS ward_name,
       n.full_name AS full_name,
       n.weekly_pay AS weekly_pay
FROM nurses n
JOIN wards w ON w.ward_id = n.ward_id
WHERE EXISTS (
  SELECT 1
  FROM nurses o
  WHERE o.ward_id = n.ward_id
    AND o.nurse_id <> n.nurse_id
    AND o.weekly_pay <= n.weekly_pay
);
