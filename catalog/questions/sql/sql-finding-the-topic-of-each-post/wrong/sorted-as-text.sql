WITH clean AS (
  SELECT post_id,
         ' ' || replace(replace(replace(replace(replace(replace(replace(replace(replace(replace(replace(lower(body), '.', ' '), ',', ' '), '!', ' '), '?', ' '), ';', ' '), ':', ' '), '(', ' '), ')', ' '), char(34), ' '), char(39), ' '), '-', ' ') || ' ' AS text
  FROM bulletin_posts
),
hits AS (
  SELECT DISTINCT c.post_id, w.topic_id
  FROM clean c
  JOIN topic_words w ON instr(c.text, ' ' || lower(w.word) || ' ') > 0
)
SELECT p.post_id,
       COALESCE((SELECT group_concat(h.topic_id, ',' ORDER BY CAST(h.topic_id AS TEXT))
                 FROM hits h
                 WHERE h.post_id = p.post_id), 'Ambiguous!') AS topic_list
FROM bulletin_posts p
ORDER BY p.post_id;
