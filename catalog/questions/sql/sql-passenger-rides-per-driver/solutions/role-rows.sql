WITH roles AS (
  SELECT driver_member AS person_id, 1 AS drove, 0 AS sat
  FROM club_lifts
  UNION ALL
  SELECT passenger_member AS person_id, 0 AS drove, 1 AS sat
  FROM club_lifts
)
SELECT person_id,
       SUM(sat) AS passenger_rides
FROM roles
GROUP BY person_id
HAVING MAX(drove) = 1;
