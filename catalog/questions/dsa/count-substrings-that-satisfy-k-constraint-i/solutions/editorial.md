## Check every substring

What's hard here: a substring has two limits, and it needs to meet only one of them. A long substring can still be good when it is nearly all ones.

Start with the direct way. Fix a start and move the end one character at a time. Keep a count of the zeros and a count of the ones. Each time at least one count is within `k`, count one substring. Then do the same from the next start.

The picture below runs this on `011010` with `k = 1`. The grid has a cell for every substring: its row is the start, its column the end. Each step fills one row.

<figure data-figure="every-substring"></figure>

No substring is skipped, so the count is right. A string of `n` characters has about n²/2 substrings, and each takes constant work. That is O(n²) time and O(1) space.

With at most 50 characters there are only 1,275 substrings, so this passes. An interviewer will ask what happens when the string is much longer. At 100,000 characters there are about 5 billion.

Now look down a column of the grid instead of along a row. The green cells always sit together at the bottom.

## Two left edges for each end

A column is one end. The question becomes: how many starts are good for this end?

Move the start to the left, and the substring only gains characters. Neither count can go down. So once both counts are over `k`, every start further left fails too. The good starts are one block, from some first good start up to the end.

To find that first good start, keep two edges:

- `first_zero` is the furthest-left start with at most `k` zeros.
- `first_one` is the furthest-left start with at most `k` ones.

One limit is enough, so the smaller edge is the first good start. The number of good starts is `end - start + 1`.

When the end moves right, a count can only grow. So each edge stays or moves right, never back. This is the sliding window technique, with one window for each limit.

In the picture below, each step settles a whole column. Watch the two tinted stretches: the longer one decides how far up the green cells reach.

<figure data-figure="two-edges"></figure>

The columns add 1, 2, 3, 3, 4 and 3, which makes 16. When the character at place 2 arrives, `first_one` moves but `first_zero` does not. The substring `011` has two ones, but only one zero, so it still counts.

The code finds each count by subtraction. `zeros[i]` holds the number of zeros in the first `i` characters. The zeros from `first_zero` to `end` are then `zeros[end + 1] - zeros[first_zero]`.

### Why nothing is missed

Every substring has one end, so it sits in exactly one column. In that column it is counted when its start is at or after the smaller edge. That is exactly when at least one count is within `k`. So each good substring is counted once, and no other is counted.

### Two traps

- **Using the larger edge.** That asks for both limits at once. On `111` with `k = 1` it returns 3, but the answer is 6, because no substring has a zero.
- **Adding 1 for each end.** Many starts can be good for one end. On `0110` with `k = 1` it returns 4, but the answer is 9.

### Cost

Each edge moves right at most `n` times over the whole run, so the pass is O(n) time. The two lists of counts take O(n) space.
