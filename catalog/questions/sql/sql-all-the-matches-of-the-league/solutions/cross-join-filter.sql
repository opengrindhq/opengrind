SELECT h.crew_name AS home_crew, a.crew_name AS away_crew
FROM regatta_crews h
CROSS JOIN regatta_crews a
WHERE h.crew_id <> a.crew_id
ORDER BY h.crew_id, a.crew_id;
