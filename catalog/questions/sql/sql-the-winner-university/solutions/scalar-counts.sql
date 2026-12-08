SELECT CASE
         WHEN (SELECT COUNT(DISTINCT student_id) FROM ferncliff_scores WHERE score >= 90)
            > (SELECT COUNT(DISTINCT student_id) FROM marlow_scores WHERE score >= 90) THEN 'Ferncliff'
         WHEN (SELECT COUNT(DISTINCT student_id) FROM marlow_scores WHERE score >= 90)
            > (SELECT COUNT(DISTINCT student_id) FROM ferncliff_scores WHERE score >= 90) THEN 'Marlow'
         ELSE 'No Winner'
       END AS winner;
