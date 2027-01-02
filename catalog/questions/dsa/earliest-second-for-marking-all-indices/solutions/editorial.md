## Check each second in turn

Decrements can go anywhere, but a mark must wait for a second that lists its position. So each second raises a question: decrement now, or mark?

Ask something easier first. Pick one second, say `limit`, and ask only whether everything can be marked by then.

A position may be listed several times by `limit`. Mark it at its last listing. That leaves the most time to bring its value down, and waiting costs nothing: the mark takes one second either way.

Now the mark seconds are fixed, and every other second is free for a decrement. Take the marks in time order. Before each one, two numbers matter:

- **Decrements due:** the value of this position, plus the values of all positions marked earlier.
- **Free seconds:** the seconds before this mark, less one for each earlier mark.

If more decrements are due than there are free seconds, `limit` is too early. The picture below runs this check on the third example, for seconds 4, 5 and 6. Before second 4, position 2 is never listed. Watch the two rows of boxes at the bottom.

<figure data-figure="weigh-marks"></figure>

If every mark passes, a plan exists: spend the free seconds on the positions in the order of their marks. Each value then reaches 0 before its mark. If one mark fails, no order of work can help, because all of those decrements are due before it.

So try second 1, then 2, and stop at the first that passes. A second by which some position was never listed fails at once.

<figure data-figure="each-second"></figure>

### Cost

One check reads up to m seconds and sorts n marks. There can be m checks, so this takes O(m × (m + n log n)) time. The last listings and the marks take O(n) space.

A value can be a billion, and two thousand of them add up to 2 trillion. This check stops once the sum passes the free seconds, but a 64-bit sum in C++ and Java keeps it safe without relying on that.

## Binary search on the second with a work check

If everything can be marked by one second, it can be marked by any later one: follow the same plan, then do nothing. So the seconds split once, into too early and late enough. We want the first that is late enough.

One check in the middle settles a whole side. First check second `m`. If even that fails, return -1. Otherwise keep two seconds, `low` and `high`, with the answer always between them, and check the middle one.

- If it passes, no later second is the earliest. Move `high` onto it, since it may be the answer.
- If it fails, every earlier second fails too. Move `low` just past it.

Stop when they meet. The picture below runs this on the same example.

<figure data-figure="halve-seconds"></figure>

Three checks find the answer after the first one on second 7. Halving a range of possible answers like this is called binary search on the answer.

### Why nothing is missed

A second is crossed out for one of two reasons. It fails, or an earlier second also passes. The earliest second that passes is neither, so it is never crossed out.

### A trap

Earlier marks use up seconds too. In `tie-trap`, both values are 1 and the seconds list 1, 2, 1, 2. By second 3, the marks fall at seconds 2 and 3, so only second 1 is free, and 2 decrements are due. A version that counts every earlier second as free returns 3. The answer is 4.

### Cost

Each check takes O(m + n log n) time, and each one halves the range. For 2,000 seconds that is about 12 checks where the first approach may need 2,000. The total is O((m + n log n) × log m) time and O(n) space.
