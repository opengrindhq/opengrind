A zine keeps a table of pieces and a log of visits. Each row of `zine_pieces` is one piece of writing, and `writer_id` is the writer who wrote it. Each row of `zine_visits` is one time a reader opened a piece. `reader_id` is the id of that reader, and it can match a writer id, because writers also read. `piece_id` says which piece was opened. Neither table ever has an empty cell. A writer can have many pieces, and a piece can be opened many times.

Return the `writer_id` of every writer who opened at least one of their own pieces. A visit counts only when the reader is the writer of the piece opened. A writer who only opened other writers' pieces is left out, and so is a writer whose pieces nobody opened. Each writer appears once, however many times they opened their own pieces. If no writer qualifies, the answer has no rows.

## Output

One column, `writer_id`, with one row for each writer who qualifies. The rows come in ascending order of `writer_id`. Each writer appears once.
