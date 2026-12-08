SELECT points,
       ROW_NUMBER() OVER (ORDER BY points DESC) AS place
FROM bake_entries
ORDER BY points DESC;
