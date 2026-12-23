WITH drivers AS (
  SELECT DISTINCT driver_member AS person_id
  FROM club_lifts
),
seat_counts AS (
  SELECT passenger_member AS person_id, COUNT(*) AS lifts_taken
  FROM club_lifts
  GROUP BY passenger_member
)
SELECT d.person_id AS person_id,
       s.lifts_taken AS passenger_rides
FROM drivers d
JOIN seat_counts s ON s.person_id = d.person_id;
