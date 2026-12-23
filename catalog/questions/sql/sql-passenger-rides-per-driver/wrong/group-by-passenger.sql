SELECT passenger_member AS person_id,
       COUNT(*) AS passenger_rides
FROM club_lifts
GROUP BY passenger_member;
