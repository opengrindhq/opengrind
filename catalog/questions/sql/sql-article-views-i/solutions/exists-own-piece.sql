SELECT DISTINCT p.writer_id
FROM zine_pieces p
WHERE EXISTS (SELECT 1 FROM zine_visits v WHERE v.piece_id = p.piece_id AND v.reader_id = p.writer_id)
ORDER BY p.writer_id;
