WITH numbered AS (
  SELECT audition_id, voice_part,
         ROW_NUMBER() OVER (PARTITION BY voice_part ORDER BY score) AS position,
         COUNT(*) OVER (PARTITION BY voice_part) AS group_size
  FROM choir_auditions
)
SELECT audition_id, voice_part,
       ROUND(CAST(position - 1 AS REAL) / (group_size - 1), 2) AS percentile
FROM numbered
ORDER BY voice_part, audition_id;
