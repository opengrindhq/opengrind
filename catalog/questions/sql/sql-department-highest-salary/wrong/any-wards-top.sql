SELECT w.ward_name AS ward_name,
       n.full_name AS full_name,
       n.weekly_pay AS weekly_pay
FROM nurses n
JOIN wards w ON w.ward_id = n.ward_id
WHERE n.weekly_pay IN (
  SELECT MAX(weekly_pay)
  FROM nurses
  GROUP BY ward_id
);
