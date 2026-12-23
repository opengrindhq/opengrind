Each row of `recitals` is one piece that one soloist performed under one conductor.

A soloist can perform under several conductors, and a conductor can lead several soloists. The same piece can be listed for several soloist and conductor pairs, but only once for each pair. No column is ever NULL.

Find every soloist and conductor pair who performed at least three pieces together.

## Output

Three columns: `soloist`, `conductor` and `pieces_together`, the number of pieces the pair performed together. One row for each such pair, ordered by `soloist`, then by `conductor`, both ascending.
