SELECT p.patron_name
FROM patrons p
WHERE NOT EXISTS (
  SELECT 1 FROM cafe_items i
  WHERE NOT EXISTS (
    SELECT 1 FROM cafe_purchases u
    WHERE u.patron_id = p.patron_id AND u.item_code = i.item_code
  )
);
