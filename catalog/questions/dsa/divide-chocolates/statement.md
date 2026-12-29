A chocolate bar is a row of chunks. Chunk `i` has sweetness `arr[i]`. Make `k` cuts between chunks, so the bar splits into `k + 1` pieces. Each piece is a run of one or more neighbouring chunks, and every chunk belongs to exactly one piece.

<figure data-figure="question"></figure>

The sweetness of a piece is the sum of its chunks. Choose the cuts so that the least sweet piece is as sweet as possible, and return that piece's sweetness.

When `k` is 0 there are no cuts, and the whole bar is one piece.

## Constraints

- `1 <= arr.length <= 50000`
- `0 <= k < arr.length`
- `1 <= arr[i] <= 10000`
