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
               WHERE t.post_id = s.post_id AND t.taken_down_on >= s.flagged_on)
             THEN 1 ELSE 0 END) AS removed_posts
  FROM spam s
  GROUP BY s.flagged_on
),
shares AS (
  SELECT 100.0 * removed_posts / flagged_posts AS removed_pct
  FROM daily
)
SELECT ROUND(AVG(removed_pct), 2) AS avg_removed_pct
FROM shares;
