WITH drivers AS (
  SELECT DISTINCT driver_member AS person_id
  FROM club_lifts
),
seat_counts AS (
  SELECT passenger_member AS person_id, COUNT(*) AS lifts_taken
  FROM club_lifts
  WHERE passenger_member <> driver_member
  GROUP BY passenger_member
)
SELECT d.person_id AS person_id,
       COALESCE(s.lifts_taken, 0) AS passenger_rides
FROM drivers d
LEFT JOIN seat_counts s ON s.person_id = d.person_id;
