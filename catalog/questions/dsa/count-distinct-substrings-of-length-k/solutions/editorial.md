## Compare with every earlier piece

Every piece of length `k` is easy to find: start at a position and take `k` letters. The hard part is not counting the same piece twice.

So count a piece only the first time it appears. Take the pieces from left to right, and compare each one with the pieces that start before it. If none is the same, add one to the count.

The picture below runs this on the first example. The grid has a blank cell for every pair of a piece and an earlier one. Watch the rows get longer as the pieces go on.

<figure data-figure="compare"></figure>

This is correct, because each different piece is counted once, at its first appearance. But it is slow. A password of 100,000 letters with few repeats needs about 5 billion comparisons, and one comparison may read `k` letters. That is O(n² × k) time in the worst case. It keeps only the current piece, so the space is O(k).

Every row of that grid asks one question: has this piece come before? We need the answer without walking along the row.

## Set of windows

A set holds each value once, and it can say whether it has a value without going through them all. So drop every piece into a set. A piece that comes back changes nothing, and at the end the size of the set is the answer.

The picture below runs this on the same password. Watch the size: it grows only when a piece is new. Each row of comparisons is now settled by one question.

<figure data-figure="collect"></figure>

The `k` letters under the brace move right by one position at each step. This is called a sliding window. A set that finds its values by a number worked out from their letters is called a hash set.

### Why nothing is missed

Every substring of length `k` has a start position, and we visit every start that has `k` letters after it. So every substring reaches the set. The set keeps equal ones once, so its size counts the different ones.

Two slips break this:

- **Jumping by `k`.** Substrings may overlap. On `abcdef` with `k = 2`, the jumps find only `ab`, `cd` and `ef`. The answer is 5, because `bc` and `de` count too.
- **Going too far.** The last start is `n - k`, where `n` is the length of the password. Later starts have fewer than `k` letters left. On `abc` with `k = 4`, taking what is left at each start gives `abc`, `bc` and `c`, so 3. The answer is 0.

When `k` is longer than the password, there is no valid start. The loop never runs, and the empty set has size 0.

### Cost

There are `n - k + 1` pieces, fewer than `n` when `k` is above 1. Copying one and looking it up reads its `k` letters, so the time is O(n × k) on average. For 100,000 letters and `k = 100` that is about 10 million letters.

The set may hold every piece, each `k` letters long, so the space is O(n × k).
