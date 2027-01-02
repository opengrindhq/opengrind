## Extend from every earlier position

Keeping a number can cost a switch now and another one later. In `[4, 4, 9, 4, 4]`, keeping the 9 costs two. So we can't decide on a number by looking at it alone.

Look instead at how a subsequence ends. Only two things decide what it may keep next: its last value, and how many switches it has used.

So for each position and each switch count, store the longest subsequence that ends there. The count is a limit: a box for one switch also covers using none. This is dynamic programming, because each box is built from boxes already filled.

To fill a position's boxes, try every earlier position as the element kept just before it:

- **Same value.** No switch is paid, so add one to the box with the same limit.
- **Different value.** One switch is paid, so add one to the box with a limit one smaller.

The picture below runs this on the first example. Blue is the earlier position, and purple is the one being filled. Watch the arrow into the bottom row. For equal values it starts in the same row. For a switch it starts in the row above.

<figure data-figure="pairs"></figure>

The best subsequence may end anywhere, so the answer is the largest box in the last row.

Nothing is missed, because every kept element is either the first one or follows some earlier position. But 5,000 numbers make over 12 million pairs, each with up to 51 limits. That is O(n² k) time, which is too slow, and O(n k) space.

## Keep the best end value and runner-up for each switch count

Most of those earlier positions never win. Look at the four 4s in the last picture: each later 4 has bigger boxes than the one before. A new 4 can always join the end of an older 4's subsequence. So one row for each value is enough, and the latest numbers replace the old ones.

Switching needs even less. Every switch costs the same one, whatever value we leave. So only the longest subsequence that ends in a different value matters.

Each new number `x` now has two choices for each limit:

- **Repeat.** Add one to the box in `x`'s own row.
- **Switch.** Add one to the longest other value's box, one column to the left.

The picture below runs this on the fourth example. Purple is the row being rewritten. Blue is the longest other value in a column. An arrow shows where a switch wins.

<figure data-figure="values"></figure>

To find the longest other value without scanning every row, keep two entries for each limit: the longest value and the runner-up. If the longest is `x` itself, use the runner-up. It has a different value, so the switch is real.

### Why nothing is missed

The element kept before `x` is either another `x` or a different value. The first case is the repeat. In the second, a longer subsequence is always at least as good, so the longest one covers all the others.

Read one column to the left for a switch. Reading the same column makes switches free. On the first example, that returns 5 instead of 4.

### Is the runner-up needed?

It can never beat a repeat. If `x` itself is the longest in a column, repeating `x` gives at least as much as any switch from that column. So one best length for each limit also works, but then the order matters.

Each number must read the old lengths before it writes new ones. Say we update one best length in place, from limit 0 upwards. Then a number can extend a subsequence it has just joined, and is counted twice. On `[4, 4, 4, 4, 4]` with `k = 2` that returns 7. Going from the highest limit down avoids it. The runner-up avoids it too, because it is never `x`.

### Cost

Each number does constant work for each limit, so this is O(n k) time. There is one row for each distinct value, so space is O(d k) for `d` distinct values.
