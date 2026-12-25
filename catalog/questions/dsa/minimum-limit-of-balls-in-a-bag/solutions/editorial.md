## Try each limit in order

You can see which bag is largest, but not how to cut it. Halving the largest bag again and again looks right, and it isn't. In the third example, one bag of 12 has 5 splits. Halving leaves a bag of 3, because the first cuts were in the wrong places. Six bags of 2 also take 5 splits.

So don't choose cuts. Choose a limit, the most balls any bag may hold at the end, and count the splits it needs.

Take one bag of 10 balls. The picture below cuts it for a limit of 4, then for a limit of 5.

<figure data-figure="one-bag"></figure>

The new bags are the size divided by the limit, rounded up. The splits are one fewer. In code, that is `(bag - 1) // limit`, a division that rounds down.

Add this up over every bag. If the total is within the budget of splits, the limit works.

Now try limit 1, then 2, then 3, and stop at the first that works. The picture below runs this on the second example. Watch the splits fall as the limit rises.

<figure data-figure="try-each"></figure>

This is correct, because every smaller limit was tried first. It always stops, because the largest bag as the limit needs no splits. But a bag can hold a billion balls, and each try reads every bag. That is O(n × max(nums)) time and O(1) space.

The total can also pass what 32 bits hold. At limit 1, 100,000 bags of a billion need about 100 trillion splits. Use a 64-bit sum in C++ and Java.

## Search on the answer

A bigger limit never needs more splits. So if one limit works, every bigger limit works too. If one limit needs too many splits, so does every smaller one.

The picture below shows the splits for every limit in the second example. Watch where the columns first fit inside the orange band, the splits allowed.

<figure data-figure="one-block"></figure>

We want the first limit that works, and one count in the middle settles a whole side.

Keep two limits, `low` and `high`, with the answer always between them. Start `low` at 1, and `high` at the largest bag. Then count the splits for the middle limit, `mid`.

- If `mid` works, no bigger limit can be the smallest. Move `high` onto `mid`, which may be the answer.
- If `mid` needs too many splits, so does every smaller limit. Move `low` to `mid + 1`.

Stop when `low` and `high` meet. The picture below runs this on the same bags. The crossed-out limits never need another look.

<figure data-figure="halve-limits"></figure>

Three counts found the answer, where trying in order took five. Halving a range of possible answers like this is called binary search on the answer.

### Why nothing is missed

A limit is crossed out for one of two reasons. It needs too many splits, or a smaller limit also works. The smallest limit that works is neither, so it is never crossed out. `mid` is always below `high`, so each count shrinks the range until one limit is left.

### A trap

Counting `bag // limit` splits is one too many when a bag divides evenly. In `six-once-trap`, a bag of 6 may be split once. Two bags of 3 need one split, but this version counts two. It rules out 3 and returns 4.

### Cost

Each count reads all n bags, and each count halves the range. A range of a billion limits needs about 30 counts. That is O(n log(max(nums))) time. Only a few numbers are kept, so space is O(1).
