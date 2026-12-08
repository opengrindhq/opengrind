SELECT w.ward_name AS ward_name,
       n.full_name AS full_name,
       n.weekly_pay AS weekly_pay
FROM wards w
LEFT JOIN nurses n ON n.ward_id = w.ward_id
WHERE n.weekly_pay = (
  SELECT MAX(m.weekly_pay)
  FROM nurses m
  WHERE m.ward_id = w.ward_id
)
   OR n.nurse_id IS NULL;
