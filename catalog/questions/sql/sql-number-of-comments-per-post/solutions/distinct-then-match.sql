WITH posts AS (
  SELECT DISTINCT item_id AS post_id
  FROM submissions
  WHERE parent_id IS NULL
),
comments AS (
  SELECT DISTINCT item_id, parent_id
  FROM submissions
  WHERE parent_id IS NOT NULL
)
SELECT p.post_id AS post_id,
       COUNT(c.item_id) AS comment_count
FROM posts p
LEFT JOIN comments c ON c.parent_id = p.post_id
GROUP BY p.post_id
ORDER BY p.post_id;
