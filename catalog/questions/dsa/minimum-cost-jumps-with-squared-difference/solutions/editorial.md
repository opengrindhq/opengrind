## Layer by layer, checking every earlier index

One jump over a big gap is dear, because the gap is squared. Two smaller jumps can cost less, but each landing adds its own charge. So we can't tell in advance where to stop.

Work one jump at a time. After each jump, keep the cheapest cost of standing on every index. Call `a[i]` the height of index `i`. To land on `j`, every earlier index `i` makes an offer: what it has paid, plus `(a[i] - a[j])^2`, plus `b[j]`. Keep the smallest offer.

The picture below fills these costs for the fourth example. Watch index 2: it costs 4 with one jump and 3 with two.

<figure data-figure="offers"></figure>

Each new row starts as a copy of the old one, because using fewer jumps is allowed. Without the copy, only routes with exactly that many jumps survive. The picture below shows that mistake on `a = [5, 5, 5]`.

<figure data-figure="forgets"></figure>

With the copy, the method is correct, since the last jump of any route comes from some earlier index. But it checks every pair of indices for every jump. That is O(k n²) time and O(n) space. With 3,000 indices and 30 jumps, that is about 135 million offers.

## Layer by layer with a line tree

Every index asks the same question: which earlier index makes the smallest offer to me? We need to answer without asking them all.

Say we land at height `x`. The offer from `i` is `best[i] + (a[i] - x)^2`. Multiply out the square:

`x^2 - 2 * a[i] * x + (best[i] + a[i]^2)`

The `x^2` is the same from every index, so it can't change who wins. Leave it out, and what remains is a straight line in `x`. **Each earlier index is one line, and the best offer is the lowest line at our height.**

<figure data-figure="lines"></figure>

Now we need a place to keep lines that finds the lowest one at any height. Split the heights into boxes. The top box covers all of them, and each box below covers half of its parent's. Each box keeps one line.

When a new line meets the line in a box, compare them at the middle height. The lower one stays. Two lines cross at most once, so the loser can still be lower on one side only. It moves down to that half, or is dropped if it wins at neither end.

<figure data-figure="duel"></figure>

This is called a Li Chao tree. The lowest line at a height is always in one of the boxes that cover it, because a line is only sent away from heights where another line is at least as low. So ask those boxes, one per level, and take the minimum.

The picture below runs the whole method. Each index first asks the tree, then puts back `x^2` and adds `b[j]`. Only after that does its own line go in, so a jump can only go forward.

<figure data-figure="ask"></figure>

### What breaks a near-miss

Empty the tree before each jump. A line left from the last jump may belong to a later index, and a route could then step backward. On `a = [0, 10, 5, 15]` with free landings and four jumps, that returns 75. The answer is 125.

Don't throw the loser of a comparison away. On the second example, that returns 29 instead of 18.

### Cost

Let C be the number of heights, `max(a) + 1`. Adding a line or asking visits one box per level, about log C of them. There are `n` of each per jump, so that part takes O(k n log C) time. Emptying the boxes adds O(k C), so the total is O(k (n log C + C)). The boxes take O(C) space and the costs O(n). With heights up to 10,000, that is at most 15 boxes per visit instead of up to 2,999 earlier indices.
