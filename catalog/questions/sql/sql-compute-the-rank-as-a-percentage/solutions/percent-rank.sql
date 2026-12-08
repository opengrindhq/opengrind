SELECT audition_id AS audition_id,
       voice_part AS voice_part,
       ROUND(PERCENT_RANK() OVER (PARTITION BY voice_part ORDER BY score), 2) AS percentile
FROM choir_auditions
ORDER BY voice_part, audition_id;
