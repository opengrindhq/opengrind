WITH hits AS (
  SELECT DISTINCT p.post_id, w.topic_id
  FROM bulletin_posts p
  JOIN topic_words w ON instr(' ' || p.body || ' ', ' ' || w.word || ' ') > 0
)
SELECT p.post_id,
       COALESCE((SELECT group_concat(h.topic_id, ',' ORDER BY h.topic_id)
                 FROM hits h
                 WHERE h.post_id = p.post_id), 'Ambiguous!') AS topic_list
FROM bulletin_posts p
ORDER BY p.post_id;
