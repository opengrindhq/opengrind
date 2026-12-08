SELECT p.patron_name
FROM patrons p
JOIN cafe_purchases u ON u.patron_id = p.patron_id
GROUP BY p.patron_id, p.patron_name
HAVING COUNT(DISTINCT u.item_code) = (SELECT COUNT(*) FROM cafe_items);
