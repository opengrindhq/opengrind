A zine is a small magazine. Each row of `zine_pieces` is one piece, and `writer_id` is the person who wrote it. A writer can have many pieces.

Each row of `zine_visits` is one time that a person opened a piece. `reader_id` is that person, and `piece_id` is the piece they opened, always one from `zine_pieces`. Writers read too: when a `reader_id` equals a `writer_id`, they are the same person. The same person can open the same piece many times.

No column is ever NULL.

Return the `writer_id` of every writer who opened at least one of their own pieces.

## Output

One column, `writer_id`, in ascending order. Each writer appears once. If no writer qualifies, return no rows.
