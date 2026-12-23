WITH drivers AS (
  SELECT DISTINCT driver_member AS person_id
  FROM club_lifts
)
SELECT d.person_id AS person_id,
       COUNT(*) AS passenger_rides
FROM drivers d
LEFT JOIN club_lifts p ON p.passenger_member = d.person_id
GROUP BY d.person_id;
