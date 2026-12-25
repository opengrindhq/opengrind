## Scan every neighbouring pair

One row can offer several moves, and two of them can share a sign. It is easy to stop too early or to lose one of them.

A move changes two neighbouring signs, and both must be pluses. So every move is one of the neighbouring pairs in the row. A row of `n` signs has only `n - 1` such pairs. Check them all, and no move can hide.

For each pair that is a move, build one new row. Join three pieces: the signs before the pair, then `--`, then the signs after the pair. The new row differs from `current_state` in those two places only.

The picture below runs this on `++-+++`. Watch the last two pairs. Both are moves, and both use the sign at position 4.

<figure data-figure="scan"></figure>

### Why nothing is missed

Every move has a first sign, and the loop visits every position a first sign can have. Each pair is checked in `current_state`, which never changes. So one move can't spoil the next. No row comes twice either, because each move changes a different pair of positions.

That is why each move needs its own copy. Suppose you flip the signs in `current_state` itself and carry on. On `+++`, the first move leaves `--+`. The second pair is now `-+`, so its move is lost. The right answer has two rows, `--+` and `+--`.

The end of the loop is the other place to slip. The last pair starts at position `n - 2`. A loop that stops one pair earlier returns nothing on `-++`, where the answer is `---`.

### Cost

There are `n - 1` pairs, and checking one takes constant time. Building a row copies `n` signs. With pluses everywhere, every pair is a move, so there are `n - 1` rows of `n` signs. That is O(n²) time.

The returned rows take O(n²) space in that case. No method can do better in the worst case, because the answer itself is that long. A row with no moves costs only O(n) time.
