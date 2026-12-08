SELECT p.patron_name
FROM patrons p
JOIN cafe_purchases u ON u.patron_id = p.patron_id
JOIN cafe_items i ON i.item_code = u.item_code
GROUP BY p.patron_id, p.patron_name
HAVING COUNT(DISTINCT i.item_code) = (SELECT COUNT(*) FROM cafe_items);
