SELECT baker_no,
       weekly_wage AS bonus
FROM bakers
WHERE baker_no % 2 = 1 AND substr(given_name, 1, 1) <> 'M'
ORDER BY baker_no;
