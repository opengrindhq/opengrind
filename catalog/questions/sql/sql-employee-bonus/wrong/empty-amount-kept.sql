SELECT m.full_name, s.amount_gbp
FROM choir_members m
LEFT JOIN stipends s ON s.member_id = m.member_id
WHERE s.member_id IS NULL OR s.amount_gbp < 1000 OR s.amount_gbp IS NULL;
