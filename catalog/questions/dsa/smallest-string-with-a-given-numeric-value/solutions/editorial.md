## Try strings in dictionary order

Many strings have the right length and total. We want the one that comes first in dictionary order.

The simplest way is to go through the strings in that order and stop at the first with total `k`. The picture below does this for the third example, `n = 3` and `k = 30`. Watch the largest total in each row.

<figure data-figure="in-order"></figure>

This is correct, since the first match in order is the answer. But each extra letter makes 26 times as many strings. Seven letters already make 8 billion, and `n` can be 100,000. The time is O(26^n × n), and the space is O(n).

## Choose each letter from the front, checking the rest

In the picture, `aa` failed as a whole. The last letter would have needed 28 points, and `z` holds only 26. One check rules out the whole row.

So settle one position at a time, from the left. If `left` letters come later, they can hold any total from `left` (all `a`) to `26 * left` (all `z`). Take the smallest letter whose leftover points fall in that range. Watch the grey letters in the picture below: each leaves too much.

<figure data-figure="front"></figure>

Every smaller letter was ruled out by the check, and the letter taken always leaves a total the rest can reach. So each position gets the smallest letter possible, and we never go back.

Each position tries up to 26 letters. That is O(26 × n) time, and O(n) space for the string.

## Place only the spare points

We don't have to try letters at all. Every letter is worth at least 1, so start with `n` letters `a`. That uses `n` points, and only the other `k - n` are spare.

Dictionary order is decided at the first position that differs. So a spare point does the least harm in the last letter. Each letter can take 25 before it is `z`. When the last one is full, move one position to the left.

<figure data-figure="spare"></figure>

### Why no string is smaller

Points only reach a letter when every letter after it is already `z`. The picture below tries to beat `acz`.

<figure data-figure="why"></figure>

Take any other string with total `k`, and the first position where it differs from ours. Could its letter there be smaller? If ours is `a`, nothing is smaller. If ours is not `a`, every letter after it is already `z`. A smaller letter would lose points that no later letter could make up. So its letter is larger, and it comes later.

The two ends need no special code. If `k = n`, nothing is spare and every letter stays `a`. If `k = 26 * n`, every letter takes 25 and becomes `z`.

### Two near misses

Giving the spare points to the first letters gets the total right and the order wrong:

<figure data-figure="front-first"></figure>

Handing out all `k` points, instead of the spare ones, forgets the 1 that each earlier letter needs:

<figure data-figure="no-reserve"></figure>

The smallest tests that catch them are `front-filled` (length 2, total 30) and `tight-sum` (length 2, total 3).

### Cost

Each position is settled once with constant work, so the time is O(n). The string takes O(n) space. That is no more than a constant factor faster than choosing from the front, which tries at most 26 letters. The gain is a shorter loop and a simpler proof.
