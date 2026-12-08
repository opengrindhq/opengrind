SELECT baker_no,
       CASE WHEN baker_no % 2 = 1 AND given_name NOT LIKE 'M%'
            THEN weekly_wage
            ELSE 0
       END AS bonus
FROM bakers
ORDER BY baker_no;
