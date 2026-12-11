SELECT d.driver_member AS person_id,
       COUNT(p.lift_id) AS passenger_rides
FROM club_lifts d
LEFT JOIN club_lifts p ON p.passenger_member = d.driver_member
GROUP BY d.driver_member;
