WITH ranked AS (
  SELECT audition_id, voice_part,
         DENSE_RANK() OVER (PARTITION BY voice_part ORDER BY score) AS level,
         COUNT(*) OVER (PARTITION BY voice_part) AS group_size
  FROM choir_auditions
)
SELECT audition_id, voice_part,
       CASE WHEN group_size = 1 THEN 0.0
            ELSE ROUND(CAST(level - 1 AS REAL) / (group_size - 1), 2) END AS percentile
FROM ranked
ORDER BY voice_part, audition_id;
