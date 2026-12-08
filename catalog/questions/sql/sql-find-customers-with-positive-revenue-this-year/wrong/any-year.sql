SELECT DISTINCT member_id
FROM club_yearly_spend
WHERE revenue > 0
ORDER BY member_id;
