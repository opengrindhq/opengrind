WITH days AS (
  SELECT DISTINCT flagged_on AS day
  FROM board_flags
),
spam AS (
  SELECT DISTINCT post_id, flagged_on
  FROM board_flags
  WHERE reason = 'spam'
),
daily AS (
  SELECT d.day AS day,
         COUNT(s.post_id) AS flagged_posts,
         SUM(CASE WHEN EXISTS (
               SELECT 1 FROM board_takedowns t
               WHERE t.post_id = s.post_id AND t.taken_down_on >= s.flagged_on)
             THEN 1 ELSE 0 END) AS removed_posts
  FROM days d
  LEFT JOIN spam s ON s.flagged_on = d.day
  GROUP BY d.day
),
shares AS (
  SELECT CASE WHEN flagged_posts = 0 THEN 0.0
              ELSE 100.0 * removed_posts / flagged_posts END AS removed_pct
  FROM daily
)
SELECT ROUND(AVG(removed_pct), 2) AS avg_removed_pct
FROM shares;
