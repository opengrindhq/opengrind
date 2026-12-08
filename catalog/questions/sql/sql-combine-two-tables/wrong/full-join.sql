SELECT s.full_name, a.town, a.state_code
FROM choir_singers s
FULL OUTER JOIN singer_addresses a ON a.singer_id = s.singer_id;
