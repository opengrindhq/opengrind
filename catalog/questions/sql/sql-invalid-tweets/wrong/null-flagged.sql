SELECT line_id
FROM chat_lines
WHERE length(message) > 15 OR message IS NULL
ORDER BY line_id;
