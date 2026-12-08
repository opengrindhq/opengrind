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
SELECT h.post_id,
       group_concat(h.topic_id, ',' ORDER BY h.topic_id) AS topic_list
FROM hits h
GROUP BY h.post_id
ORDER BY h.post_id;
