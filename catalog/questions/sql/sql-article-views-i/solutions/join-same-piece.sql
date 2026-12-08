SELECT DISTINCT p.writer_id
FROM zine_pieces p
JOIN zine_visits v ON v.piece_id = p.piece_id AND v.reader_id = p.writer_id
ORDER BY p.writer_id;
