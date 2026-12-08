SELECT DISTINCT points,
       RANK() OVER (ORDER BY points DESC) AS place
FROM bake_entries
ORDER BY points DESC;
