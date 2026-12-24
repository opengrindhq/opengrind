## Count the bits of every number

Counting the ones in one number is easy. The hard part is that `n` can be a billion, so there may be a billion numbers to count.

Start with the plain way. Write each number from 1 to `n` in binary, count its ones, and add them to a total. The picture below does this for the first example, `n = 10`, one row at a time.

<figure data-figure="count-each"></figure>

It is correct, because every row is counted once. But each row costs a step of its own. A number up to `n` has about log n digits, so this is O(n log n) time. Writing one number as binary text takes O(log n) space. At a billion rows it is far too slow.

## Count each place value

Read the same grid down a column instead of across a row. Take the column worth 2. Counting up from 0, its digits go 0, 0, 1, 1, 0, 0, 1, 1, and so on.

Every column does this. The digit worth `p` stays the same for `p` numbers in a row, then flips. So the column is `p` zeros, then `p` ones, repeating every `2p` rows. We don't need to visit a pattern to count it. We can work out the ones by division.

Start the rows at 0, so each column begins at the start of a repeat. Zero has no ones, so the total doesn't change. That makes `n + 1` rows. For the column worth `p`:

- **Whole repeats:** `(n + 1) // 2p` of them fit, and each has `p` ones.
- **Leftover rows:** `(n + 1) % 2p` rows remain. They begin a new repeat, so the first `p` are zeros. Only rows past those are ones: `max(0, leftover - p)`.

The picture below takes one column per step. Watch the orange leftover rows. Sometimes they end among the zeros, and sometimes they reach the ones.

<figure data-figure="by-column"></figure>

Four columns replaced ten rows. For a billion, 30 columns replace a billion rows.

### Why nothing is missed

Every 1 digit sits in exactly one column. In that column, its row is either inside a whole repeat or in the leftover, never both. So each 1 is counted once.

We stop at the largest power of two that is at most `n`. In any higher column, every digit is 0.

### The leftover matters

It is tempting to count only the whole repeats. The picture below tries that on `n = 2`.

<figure data-figure="drop-leftover"></figure>

The number 2 has its only 1 in a leftover row, so the shortcut returns 1. The answer is 2.

### The total outgrows the limit

At `n = 134217727` the total is already past 1000000007, so take the remainder before returning. In C++ and Java, keep the total in a 64-bit integer. Near a billion it no longer fits in 32 bits.

### Cost

There is one step of constant work per column, and about log n columns. That is O(log n) time. Only a few numbers are stored, so it is O(1) space.
