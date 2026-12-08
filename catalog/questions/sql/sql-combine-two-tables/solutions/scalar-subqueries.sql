SELECT s.full_name,
       (SELECT a.town FROM singer_addresses a WHERE a.singer_id = s.singer_id) AS town,
       (SELECT a.state_code FROM singer_addresses a WHERE a.singer_id = s.singer_id) AS state_code
FROM choir_singers s;
