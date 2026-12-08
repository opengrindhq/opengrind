WITH distinct_points AS (
  SELECT DISTINCT points FROM bake_entries
)
SELECT points,
       DENSE_RANK() OVER (ORDER BY points DESC) AS place
FROM distinct_points
ORDER BY points DESC;
