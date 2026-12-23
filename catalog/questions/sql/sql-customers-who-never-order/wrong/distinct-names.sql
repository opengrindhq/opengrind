SELECT DISTINCT r.rider_name
FROM riders r
WHERE NOT EXISTS (
  SELECT 1
  FROM rentals t
  WHERE t.rider_id = r.rider_id
);
