WITH total AS (
  SELECT COUNT(*) AS n FROM bakers
),
entrants AS (
  SELECT contest_id, COUNT(DISTINCT baker_id) AS people
  FROM contest_entries
  GROUP BY contest_id
)
SELECT entrants.contest_id AS contest_id,
       ROUND(100.0 * entrants.people / total.n, 2) AS percentage
FROM entrants
CROSS JOIN total
ORDER BY percentage DESC, entrants.contest_id ASC;
