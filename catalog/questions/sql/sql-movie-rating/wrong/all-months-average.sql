WITH member_counts AS (
  SELECT m.member_name AS name, COUNT(*) AS n
  FROM scores s
  JOIN members m ON m.member_id = s.member_id
  GROUP BY m.member_id, m.member_name
),
top_member AS (
  SELECT name AS pick
  FROM member_counts
  ORDER BY n DESC, name ASC
  LIMIT 1
),
all_avgs AS (
  SELECT film_id, AVG(stars) AS avg_stars
  FROM scores
  GROUP BY film_id
),
top_film AS (
  SELECT f.film_title AS pick
  FROM all_avgs
  JOIN films f ON f.film_id = all_avgs.film_id
  ORDER BY all_avgs.avg_stars DESC, f.film_title ASC
  LIMIT 1
)
SELECT pick FROM top_member
UNION ALL
SELECT pick FROM top_film;
