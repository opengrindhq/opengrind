WITH spam AS (
  SELECT DISTINCT post_id, flagged_on
  FROM board_flags
  WHERE reason = 'spam'
)
SELECT ROUND(100.0 * SUM(CASE WHEN EXISTS (
               SELECT 1 FROM board_takedowns t
               WHERE t.post_id = s.post_id AND t.taken_down_on >= s.flagged_on)
             THEN 1 ELSE 0 END) / COUNT(*), 2) AS avg_removed_pct
FROM spam s;
