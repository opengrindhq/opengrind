SELECT baker_no,
       CASE WHEN baker_no % 2 = 1 AND instr(given_name, 'M') = 0
            THEN weekly_wage
            ELSE 0
       END AS bonus
FROM bakers
ORDER BY baker_no;
