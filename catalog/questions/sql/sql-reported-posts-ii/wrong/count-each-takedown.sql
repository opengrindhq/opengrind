WITH spam AS (
  SELECT DISTINCT post_id, flagged_on
  FROM board_flags
  WHERE reason = 'spam'
),
daily AS (
  SELECT s.flagged_on AS day,
         COUNT(DISTINCT s.post_id) AS flagged_posts,
         COUNT(t.takedown_id) AS removed_posts
  FROM spam s
  LEFT JOIN board_takedowns t
         ON t.post_id = s.post_id AND t.taken_down_on >= s.flagged_on
  GROUP BY s.flagged_on
)
SELECT ROUND(AVG(100.0 * removed_posts / flagged_posts), 2) AS avg_removed_pct
FROM daily;
