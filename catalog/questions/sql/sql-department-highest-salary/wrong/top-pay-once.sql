SELECT w.ward_name AS ward_name,
       n.full_name AS full_name,
       n.weekly_pay AS weekly_pay
FROM wards w
JOIN nurses n ON n.ward_id = w.ward_id
WHERE n.nurse_id = (
  SELECT m.nurse_id
  FROM nurses m
  WHERE m.ward_id = w.ward_id
  ORDER BY m.weekly_pay DESC
  LIMIT 1
);
