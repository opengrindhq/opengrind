## Try every substring

Two rules apply at once. Every letter must appear exactly `k` times, and no two neighbours may be more than 2 apart. A longer substring can break a count and then mend it, so we can't stop at the first bad count.

The simplest way is to check them all. Pick a start and read one letter at a time, keeping a count of each letter. After each letter, ask whether every count is exactly `k`.

The distance rule does let us stop. Once two neighbours are too far apart, every longer substring from this start holds them too.

The picture below runs this on the fourth example. The grid has a cell for every substring: its row is the start, its column the end.

<figure data-figure="every-start"></figure>

Each letter read costs a look at up to 26 counts. A word of `n` letters can have about `n² / 2` substrings, so this is O(26 · n²) time. The space is O(26), for the counts. At 100,000 letters that is about 5 billion substrings, which is too slow.

## Windows inside pieces

### Cut the word first

A complete substring never holds two neighbours that are more than 2 apart. So cut the word at each such pair. Every complete substring then lies inside one piece, and the distance rule is settled for good.

Watch the grid below: one cut crosses out a whole block of cells.

<figure data-figure="cut"></figure>

A distance of exactly 2 is allowed, so it is no cut. Cutting there breaks `two-apart-trap`, the word `ac` with `k = 1`. That mistake finds 2 substrings, and the answer is 3.

### Only a few lengths can work

Now only the counts are left. Suppose a complete substring has `m` different letters. Each appears `k` times, so its length is exactly `m × k`.

There are only 26 letters, so at most 26 lengths are worth checking. In each piece, `m` runs from 1 to the number of different letters there, as long as `m × k` letters fit.

For one length, move a window along the piece. A window here is a stretch of neighbouring letters of fixed length. At each move one letter joins and one leaves, so only those two counts change. This is called a sliding window.

We also keep one number, `good`: how many letters appear exactly `k` times in the window. It changes only when a count reaches `k` or moves off it.

In the picture below, each full window is one cell of the grid. Watch `good`: when it equals `m`, the cell turns green.

<figure data-figure="windows"></figure>

### Why one number is enough

If `good` equals `m`, those `m` letters fill `m × k` places. That is the whole window, so no other letter fits in it. The window is complete.

Nothing is missed either. Every complete substring lies in one piece and has one of the lengths we try. It is counted once, because its length fixes `m`.

Checking only that the window has `m` different letters is not enough. On the fourth example, `bbbd` has two different letters and the right length. But `b` appears 3 times and `d` once.

### Cost

For each length, every letter of a piece joins once and leaves at most once. There are at most 26 lengths, so this is O(26 · n) time. The space is O(26): the counts for one window, started again for each length.
