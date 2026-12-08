Each row of `recitals` is one piece that one soloist performed under one conductor. A soloist can appear with several conductors, and a conductor with several soloists. The same piece can appear for several pairs, but a piece is listed at most once for each soloist and conductor pair. No column is ever NULL.

Return each soloist and conductor pair that performed together on three or more pieces. Count the pieces of each pair, and count a pair's pieces under that conductor only. A pair with exactly three pieces qualifies. A pair with two pieces does not.

## Output

Three columns: `soloist`, `conductor`, and `pieces_together`, the number of pieces that pair performed together. One row for each qualifying pair, ordered by `soloist` ascending, then by `conductor` ascending. No two rows share both names, so the order is fixed.
