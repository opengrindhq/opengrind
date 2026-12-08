SELECT m.full_name, s.amount_gbp
FROM choir_members m
JOIN stipends s ON s.member_id = m.member_id
WHERE s.amount_gbp < 1000
UNION ALL
SELECT m.full_name, NULL
FROM choir_members m
WHERE NOT EXISTS (SELECT 1 FROM stipends s WHERE s.member_id = m.member_id);
