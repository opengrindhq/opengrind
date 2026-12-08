SELECT DISTINCT l.first_singer AS singer_id, p.page_id AS page_id
FROM singer_links l
JOIN page_fans p ON p.singer_id = l.second_singer
WHERE NOT EXISTS (
  SELECT 1 FROM page_fans q WHERE q.singer_id = l.first_singer AND q.page_id = p.page_id
)
ORDER BY singer_id, page_id;
