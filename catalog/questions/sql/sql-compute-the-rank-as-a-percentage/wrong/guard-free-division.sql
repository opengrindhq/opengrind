WITH ranked AS (
  SELECT audition_id, voice_part,
         RANK() OVER (PARTITION BY voice_part ORDER BY score) AS place,
         COUNT(*) OVER (PARTITION BY voice_part) AS group_size
  FROM choir_auditions
)
SELECT audition_id, voice_part,
       ROUND(CAST(place - 1 AS REAL) / (group_size - 1), 2) AS percentile
FROM ranked
ORDER BY voice_part, audition_id;
