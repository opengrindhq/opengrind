SELECT s.shoot_title AS shoot_title,
       ROUND(AVG(c.years_experience), 2) AS avg_years_experience
FROM shoots s
LEFT JOIN staffing st ON st.shoot_id = s.shoot_id
LEFT JOIN crew c ON c.crew_id = st.crew_id
GROUP BY s.shoot_id, s.shoot_title;
