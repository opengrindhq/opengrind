SELECT ward_name, full_name, weekly_pay
FROM (
  SELECT w.ward_name AS ward_name,
         n.full_name AS full_name,
         n.weekly_pay AS weekly_pay,
         MAX(n.weekly_pay) OVER (PARTITION BY n.ward_id) AS top_pay
  FROM nurses n
  JOIN wards w ON w.ward_id = n.ward_id
) t
WHERE weekly_pay = top_pay;
