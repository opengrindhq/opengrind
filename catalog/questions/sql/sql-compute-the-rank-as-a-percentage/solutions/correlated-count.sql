SELECT a.audition_id AS audition_id,
       a.voice_part AS voice_part,
       ROUND(
         CASE
           WHEN (SELECT COUNT(*) FROM choir_auditions o
                 WHERE o.voice_part = a.voice_part AND o.audition_id <> a.audition_id) = 0 THEN 0.0
           ELSE 1.0 * (SELECT COUNT(*) FROM choir_auditions l
                       WHERE l.voice_part = a.voice_part AND l.score < a.score)
                    / (SELECT COUNT(*) FROM choir_auditions o
                       WHERE o.voice_part = a.voice_part AND o.audition_id <> a.audition_id)
         END, 2) AS percentile
FROM choir_auditions a
ORDER BY a.voice_part, a.audition_id;
