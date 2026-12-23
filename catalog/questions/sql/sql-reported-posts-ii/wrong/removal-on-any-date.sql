WITH spam AS (
  SELECT DISTINCT post_id, flagged_on
  FROM board_flags
  WHERE reason = 'spam'
),
daily AS (
  SELECT s.flagged_on AS day,
         COUNT(*) AS flagged_posts,
         SUM(CASE WHEN EXISTS (
               SELECT 1 FROM board_takedowns t
               WHERE t.post_id = s.post_id)
             THEN 1 ELSE 0 END) AS removed_posts
  FROM spam s
  GROUP BY s.flagged_on
)
SELECT ROUND(AVG(100.0 * removed_posts / flagged_posts), 2) AS avg_removed_pct
FROM daily;
