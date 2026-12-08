SELECT p.item_id AS post_id,
       (SELECT COUNT(DISTINCT c.item_id)
        FROM submissions c
        WHERE c.parent_id = p.item_id) AS comment_count
FROM (SELECT DISTINCT item_id FROM submissions WHERE parent_id IS NULL) p
ORDER BY p.item_id;
