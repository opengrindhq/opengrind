SELECT DISTINCT writer_id
FROM zine_pieces
WHERE writer_id IN (SELECT reader_id FROM zine_visits)
ORDER BY writer_id;
