SELECT baker_no,
       CASE WHEN baker_no % 2 = 1 AND substr(given_name, 1, 1) <> 'M'
            THEN weekly_wage
            ELSE 0
       END AS bonus
FROM bakers
ORDER BY baker_no;
