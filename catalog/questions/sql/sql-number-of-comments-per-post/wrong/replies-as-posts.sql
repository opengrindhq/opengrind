SELECT parent_id AS post_id,
       COUNT(DISTINCT item_id) AS comment_count
FROM submissions
WHERE parent_id IS NOT NULL
GROUP BY parent_id
ORDER BY parent_id;
