## Walk back up to row one

Every symbol in a row comes from one symbol in the row above. The pair that replaces a symbol has two halves: one copies the source, and the other is its opposite. Which half is which depends on position. Position `k` in row `n` is half of a pair, and that pair comes from position `k / 2` rounded up (that is, `(k + 1) / 2` with whole-number division) in row `n - 1`.

So the walk goes like this. Start at position `k` in row `n`. If `k` is even, the symbol is the opposite of its source, so count one flip. If `k` is odd, it is a copy. Then move to the source position in the row above, and repeat until row 1. Row 1 holds `0`. The answer is `0` if the flips are even in number, and `1` if they are odd.

On the second example, `n = 4` and `k = 6`:

| Row | Position | Parity | Effect |
|---|---|---|---|
| 4 | 6 | even | flip, source is position 3 |
| 3 | 3 | odd | copy, source is position 2 |
| 2 | 2 | even | flip, source is position 1 |
| 1 | 1 | — | the row holds 0 |

There are two flips, so the answer is `0`.

The walk takes one step per row, so the time is O(n), and it keeps only a count and a position, so the space is O(1).
