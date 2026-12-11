SELECT d.person_id AS person_id,
       (SELECT COUNT(*)
        FROM club_lifts p
        WHERE p.passenger_member = d.person_id) AS passenger_rides
FROM (SELECT DISTINCT driver_member AS person_id FROM club_lifts) d;
