SELECT p.item_id AS post_id,
       COUNT(DISTINCT c.item_id) AS comment_count
FROM submissions p
JOIN submissions c ON c.parent_id = p.item_id
WHERE p.parent_id IS NULL
GROUP BY p.item_id
ORDER BY p.item_id;
