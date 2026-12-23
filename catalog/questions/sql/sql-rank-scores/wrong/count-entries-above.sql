SELECT d.points AS points,
       1 + (SELECT COUNT(*)
            FROM bake_entries b
            WHERE b.points > d.points) AS place
FROM (SELECT DISTINCT points FROM bake_entries) d
ORDER BY d.points DESC;
