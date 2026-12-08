SELECT s.shoot_title AS shoot_title,
       ROUND(x.avg_years, 2) AS avg_years_experience
FROM shoots s
JOIN (
  SELECT st.shoot_id AS shoot_id,
         AVG(c.years_experience) AS avg_years
  FROM staffing st
  JOIN crew c ON c.crew_id = st.crew_id
  GROUP BY st.shoot_id
) x ON x.shoot_id = s.shoot_id;
