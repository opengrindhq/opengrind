## Try every place to cut

The changes depend on where we cut, and there are many places to cut. So first ask what one cut costs, then compare the cuts.

A palindrome's first letter equals its last, its second equals the one before the last, and so on. Each such pair is a mirror pair. The picture below cuts the first example one way and checks its mirror pairs.

<figure data-figure="mirror-pairs"></figure>

No letter is in two pairs, so one change never fixes two of them. A piece therefore costs the number of its mirror pairs that differ. A middle letter has no partner and is always free.

Now try every cut. Choose where the first piece ends and work out its cost. Then cut the rest into one piece fewer, in the same way. The picture runs this on `s = "abcb"` with `k = 3`. Watch for a rest that comes up twice.

<figure data-figure="cut-tree"></figure>

It is correct, because every cut is one path down the tree. But there are C(n - 1, k - 1) ways to place the cuts. For 100 letters and 50 pieces that is about 5 × 10^28. Each way costs up to `n` steps to check, so the time is O(n · C(n - 1, k - 1)). The space is O(n) for the pieces being built.

## Fill a table of cheapest splits, one row per number of pieces

The tree is huge, but it keeps asking the same few questions. A question is only a place in the string and a number of pieces. With 100 letters and 50 pieces there are at most 5,000 of them. So we answer each one once and keep the answer.

### Work out every piece's cost first

A piece's cost is the cost of what is inside its two ends, plus 1 if the ends differ. So if shorter pieces are done first, each longer one needs a single comparison.

<figure data-figure="piece-costs"></figure>

The whole string costs 2 here, because both of its mirror pairs differ. Charging 1 for any piece that isn't a palindrome would miss that. The test `four-distinct-one-piece` catches it: `abcd` as one piece needs 2 changes.

### Then choose only where the last piece starts

Take the first few letters of the string, called a prefix. In any cut of it, look at the last piece. Once we know where that piece starts, the letters before it are a shorter prefix with one piece fewer. We only need the best answer for that shorter prefix.

Keep these answers in a table, one row for each number of pieces. In a row, `best[end]` is the fewest changes for the first `end` letters. To fill a box of the next row, try every start for the last piece. Add that piece's cost to the finished row's box for the letters before it, and keep the smallest sum.

<figure data-figure="last-piece"></figure>

Look at the last box of each row: 2 changes for one piece, 0 for two, then 1 for three. More pieces can cost more. So `k` means exactly `k`, and taking the best of all the rows would give 0 here, which is wrong.

Building longer answers from saved shorter ones is called dynamic programming.

### Why nothing is missed

Take the best cut of a prefix. Its last piece starts somewhere, and we tried that start. The letters before it can't cost less than the finished row says. So no cut beats the sum we keep.

The order of work matters too. Each row reads only the finished row above it, and each piece reads only a shorter piece.

### Cost

The grid of pieces has about n² / 2 boxes, each filled in constant time. Then each of the `k` rows has up to `n` boxes, and each box tries up to `n` starts. That is O(k · n²) time, fewer than 250,000 sums for 100 letters and 50 pieces. The grid takes O(n²) space, and the two rows only O(n).
