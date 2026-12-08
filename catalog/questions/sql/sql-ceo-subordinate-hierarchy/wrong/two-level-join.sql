SELECT c.member_name AS member_name, 1 AS depth_level, c.pay_per_shift + m.pay_per_shift AS chain_pay_total
FROM crew_members c
JOIN crew_members m ON m.member_id = c.reports_to
WHERE m.reports_to IS NULL
UNION ALL
SELECT c.member_name, 2, c.pay_per_shift + m.pay_per_shift + t.pay_per_shift
FROM crew_members c
JOIN crew_members m ON m.member_id = c.reports_to
JOIN crew_members t ON t.member_id = m.reports_to
WHERE t.reports_to IS NULL;
