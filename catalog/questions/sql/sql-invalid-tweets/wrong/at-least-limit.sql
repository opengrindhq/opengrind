SELECT line_id
FROM chat_lines
WHERE length(message) >= 15
ORDER BY line_id;
