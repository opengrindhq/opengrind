WITH friend_pairs AS (
  SELECT first_singer AS singer, second_singer AS friend FROM singer_links
  UNION
  SELECT second_singer, first_singer FROM singer_links
)
SELECT DISTINCT fp.singer AS singer_id, p.page_id AS page_id
FROM friend_pairs fp
JOIN page_fans p ON p.singer_id = fp.friend
JOIN page_fans mine ON mine.singer_id = fp.singer AND mine.page_id <> p.page_id
ORDER BY singer_id, page_id;
