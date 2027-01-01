## Ask every piece, short ones first

There are many orders to make the cuts in, and a bad cut may leave a piece that gets stuck. We can't tell which cut is safe just by looking at it.

But whether a piece can be cut down depends only on the piece. It doesn't matter which cuts led to it. So ask each piece once: may a cut leave it, and can it then be cut down to single values? Say a piece works when both are true.

A single value works. A longer piece works when its sum reaches `m` and some cut leaves two parts that both work. Going from short pieces to long ones, both parts are always answered already. Filling a table of answers like this is called dynamic programming.

The whole list is the one exception. No cut made it, so it doesn't have to reach `m`.

The picture below asks every piece of `nums = [4, 3, 2, 6]` with `m = 8`. Watch the piece `4, 3, 2`: it reaches 8, yet it is stuck.

<figure data-figure="every-piece"></figure>

There are about n²/2 pieces, and each tries up to n cuts. That is O(n³) time, and O(n²) space for the answers. With 100 values it is fast enough. But look at the grid again. The green pieces longer than one value are exactly the ones that hold the pair `2, 6`.

## Look for a neighbouring pair that reaches m

One pair of neighbours that reaches `m` is enough. Keep the pair together and cut off every other value first, one at a time, from either end.

<figure data-figure="keep-the-pair"></figure>

So nothing longer than a pair has to be measured. The picture below scans the same list. It stops at the first pair that reaches 8.

<figure data-figure="pair-found"></figure>

### When no pair reaches m

Then the answer is `false`, as long as the list has three or more values. Follow the cuts down. At some point a piece of three or more values is cut into parts of at most two values each. One of those parts must hold exactly two. That part is a pair of neighbours, and no pair reaches `m`, so the cut isn't allowed.

The picture below shows this on `nums = [1, 2, 1, 2]` with `m = 5`.

<figure data-figure="no-pair"></figure>

### The short lists

A list of two values needs one cut, which leaves two single values. So it is always `true`, even when its sum is tiny. The code returns early for one or two values. Without that, `nums = [5, 2]` with `m = 100` would wrongly give `false`.

The sum of the whole list is a tempting shortcut, and it is wrong. Four ones with `m = 3` add up to 4, but every pair adds up to 2. The answer is `false`.

### Cost

There are `n - 1` pairs, and each takes one addition and one comparison. That is O(n) time. Only the current sum is kept, so it is O(1) space.
