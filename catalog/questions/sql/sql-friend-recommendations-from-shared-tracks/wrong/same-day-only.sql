WITH shared AS (
  SELECT DISTINCT a.member_id AS member_id,
         b.member_id AS suggested_member_id,
         a.played_on AS played_on,
         a.track_id AS track_id
  FROM track_plays a
  JOIN track_plays b
    ON b.track_id = a.track_id
   AND b.played_on = a.played_on
   AND b.member_id <> a.member_id
),
qualifying AS (
  SELECT member_id, suggested_member_id
  FROM shared
  GROUP BY member_id, suggested_member_id, played_on
  HAVING COUNT(*) >= 3
)
SELECT DISTINCT q.member_id, q.suggested_member_id
FROM qualifying q
WHERE NOT EXISTS (
  SELECT 1 FROM buddy_links l
  WHERE (l.member_a = q.member_id AND l.member_b = q.suggested_member_id)
     OR (l.member_a = q.suggested_member_id AND l.member_b = q.member_id)
);
