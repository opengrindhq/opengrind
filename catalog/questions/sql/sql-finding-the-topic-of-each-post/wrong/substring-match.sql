SELECT p.post_id,
       COALESCE((SELECT group_concat(w.topic_id, ',' ORDER BY w.topic_id)
                 FROM topic_words w
                 WHERE lower(p.body) LIKE '%' || lower(w.word) || '%'), 'Ambiguous!') AS topic_list
FROM bulletin_posts p
ORDER BY p.post_id;
