SELECT member_id
FROM club_yearly_spend
WHERE spend_year = 2025
  AND revenue <> 0
ORDER BY member_id;
