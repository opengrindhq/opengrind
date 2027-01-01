## Add up every start for each piece

There are a great many places to cut, and a cut that looks fine now can spoil a later piece. Trying every split is hopeless. The count is so large that it is asked for modulo `10^9 + 7`.

So look at the last piece only. Say it starts after `start` digits. The digits before it must then be split into one piece fewer. How they were split doesn't matter, only how many ways there are.

That gives a table. Let `ways[end]` be the number of ways to cut the first `end` digits into the pieces counted so far. Using no digits and no pieces is one way. Each round adds one more piece at the end.

For a piece ending at `end`, three things must hold:

- the digit it closes on, `s[end - 1]`, is not prime;
- the digit it opens on, `s[start]`, is prime;
- it is long enough, so `start` is at most `end - min_length`.

Add up the last round's count at every `start` that passes.

The picture below runs this on the third example, which wants two pieces of at least 3 digits. Each step fills one purple box from the blue boxes in the row above. The orange boxes are too close: a piece from there would be too short.

<figure data-figure="adding"></figure>

Nothing is missed, because every split has exactly one last piece and every place for it is tried. Nothing is counted twice, because two different starts give two different splits.

Add the count in each box, not 1 for each box. With three pieces a box can hold more than one way. Adding 1 for each start gives 3 on `many-cuts`, where the answer is 6.

This takes O(k · n²) time, because each of the `k · n` boxes may look back at `n` starts. Two rows are kept, so it is O(n) space. With 1,000 digits and 250 pieces, that is too slow in Python.

## Add one piece at a time over the cut points

Look at what the slow version adds. When `end` moves one digit to the right, `start` may go one digit further, and every earlier start still counts. So the same boxes are added again and again.

Keep their sum instead. Before filling a row, go through the row above once, from left to right. Keep a running total of the boxes whose next digit is prime. Each new count is then one of those totals: the one at `end - min_length`.

The picture below fills the same grid, with the running totals in the bottom row. Watch the blue total. It is always 3 columns to the left of the purple box, the last start that is far enough back. So it has not reached the orange boxes yet.

<figure data-figure="running"></figure>

Running totals kept this way are called prefix sums. The counting itself is dynamic programming: each row is built from the one before.

### Why it's correct

The running total at `end - min_length` adds exactly the boxes the slow version added. Every allowed start is at or before that place, and the total skips those that open on a non-prime digit. So both versions fill the same numbers.

The place to read from is easy to miss by one. A piece of exactly `min_length` digits is allowed, so the start at `end - min_length` must be included. Leaving it out gives 0 on `pair-whole-piece`, where the whole string `21` is one good piece of length 2. Reading too far to the right lets in pieces that are too short, which `last-piece-too-short` catches.

Read the answer from the last round only, at `ways[n]`. That is all `n` digits in exactly `k` pieces. Keep the totals modulo `10^9 + 7` as you add.

### Cost

Each round makes one pass for the running totals and one pass to fill the row. With `k` rounds, that is O(k · n) time. Only the two rows and the totals are kept, so it is O(n) space.
