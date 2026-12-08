WITH groups AS (
  SELECT t.fare_pence AS fare_pence,
         (SELECT SUM(u.riders) FROM ferry_tallies u
          WHERE u.riders > 0 AND u.fare_pence <= t.fare_pence) AS riders_up_to
  FROM ferry_tallies t
  WHERE t.riders > 0
),
middle AS (
  SELECT (total + 1) / 2 AS low_pos, (total + 2) / 2 AS high_pos
  FROM (SELECT SUM(riders) AS total FROM ferry_tallies WHERE riders > 0) tt
  WHERE total > 0
)
SELECT ROUND(
  ((SELECT MIN(fare_pence) FROM groups WHERE riders_up_to >= middle.low_pos)
 + (SELECT MIN(fare_pence) FROM groups WHERE riders_up_to >= middle.high_pos)) / 2.0,
  1) AS median_fare
FROM middle;
