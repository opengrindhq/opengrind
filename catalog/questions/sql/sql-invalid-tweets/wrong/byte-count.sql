SELECT line_id
FROM chat_lines
WHERE length(CAST(message AS BLOB)) > 15
ORDER BY line_id;
