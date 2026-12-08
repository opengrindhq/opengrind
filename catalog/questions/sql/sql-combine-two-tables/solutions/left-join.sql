SELECT s.full_name, a.town, a.state_code
FROM choir_singers s
LEFT JOIN singer_addresses a ON a.singer_id = s.singer_id;
