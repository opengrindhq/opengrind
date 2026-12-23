## Build every row up to the target

We are asked for one row, but the rule only says how to get a row from the one above it. So the row we want seems to need every row before it.

The simplest way is to build them all. Start with row 0, which is `[1]`. Each new row starts and ends with 1. Each middle entry `j` is entry `j - 1` plus entry `j` of the row above.

The picture below makes row 4. Rows start at the left edge, so an entry's two parents are straight above it and one to the left of that. Watch the grey rows: they are never read again.

<figure data-figure="every-row"></figure>

Rows 0 to `n` hold about n²/2 entries, and each takes one addition. That is O(n²) time. We keep them all, so it is O(n²) space too. With `n` at most 33 this is instant, but it stores far more than one row.

## Update one row in place, from the right

A row reads only the row just above it. So keep a single row and turn it into the next one again and again.

Each middle entry adds the entry on its left. The order matters. The picture below goes from left to right, the way we would read the row.

<figure data-figure="from-left"></figure>

By the time an entry is worked out, the one on its left has already changed. The sum mixes two rows. Rows 0 to 2 still come out right, since they have at most one middle entry, but row 3 and every row after it is wrong.

Go from right to left instead. Now watch the entry on the left at each step: it has not been touched yet.

<figure data-figure="from-right"></figure>

Each sum reads the entry itself and its left neighbour, and both still hold the row above. An entry changes only once every sum that needs it is done. So one row is enough.

The work is the same additions as before, O(n²) time. Only one row is stored, so the space is O(n).

## Multiply up from the first entry

Both ways build rows we don't return. Can we work out row `n` from nothing but itself?

Think of routes. Start at the top 1 and go down a row at a time, either straight down or one place to the right. Every route to an entry comes through one of the two entries above it. So the number of routes to each entry follows the triangle's own rule, and each entry is that number.

A route to entry `k` of row `n` takes `n` steps, and exactly `k` of them go right. So the entry counts the ways to pick `k` steps out of `n`. It is written C(n, k) and called a binomial coefficient.

Now go from one entry to the next. The picture below does it for row 4, from entry 1 to entry 2.

<figure data-figure="pairs-twice"></figure>

The same holds at every position. Entry `k - 1` has picked `k - 1` steps, so `n - k + 1` are left for one more pick. That finds each route to entry `k` exactly `k` times, once for each right step that could have been picked last. So:

`entry k = entry (k - 1) × (n - k + 1) ÷ k`

The picture below runs this across row 4.

<figure data-figure="across"></figure>

### Why the division is exact

The product counts every route `k` times, so it is always a multiple of `k`. That is only true after multiplying. Dividing first can drop a remainder: in row 4, entry 3 is 6 × 2 ÷ 3 = 4, but 2 ÷ 3 rounds down to 0.

The product can also be much larger than the entry. In row 33 it reaches almost 20 billion, while the largest entry is about 1.17 billion. So hold the product in 64 bits where integers have 32.

### Cost

Each entry takes one multiplication and one division, so this is O(n) time. The only list is the answer itself, which is O(n) space.
