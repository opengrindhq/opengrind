WITH RECURSIVE chain(member_id, depth_level, chain_pay_total) AS (
  SELECT c.member_id, 1, t.pay_per_shift + c.pay_per_shift
  FROM crew_members c
  JOIN crew_members t ON t.member_id = c.reports_to
  WHERE t.reports_to IS NULL
    AND c.member_id IN (SELECT reports_to FROM crew_members WHERE reports_to IS NOT NULL)
  UNION ALL
  SELECT c.member_id, ch.depth_level + 1, ch.chain_pay_total + c.pay_per_shift
  FROM crew_members c
  JOIN chain ch ON c.reports_to = ch.member_id
)
SELECT m.member_name AS member_name,
       ch.depth_level AS depth_level,
       ch.chain_pay_total AS chain_pay_total
FROM chain ch
JOIN crew_members m ON m.member_id = ch.member_id;
