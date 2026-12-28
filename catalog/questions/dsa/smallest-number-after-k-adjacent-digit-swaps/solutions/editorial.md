## Pick the smallest digit within reach, one place at a time

Any digit can move to the front, but each place it moves costs a swap. We have to decide which moves are worth paying for.

Compare two strings of the same length. The first place where they differ decides which is smaller, whatever comes after. So fill the places from the left, and give each one the smallest digit we can afford to bring there.

Moving a digit up by three places takes three swaps, one for each digit it passes. So `k` swaps can bring any of the next `k` digits to the current place. If the smallest digit appears twice in that stretch, take the nearer copy. It gives the same digit for fewer swaps.

The picture below runs the first example, `num = "72826"` with `k = 4`. Watch the coloured stretch shrink as the swaps are spent.

<figure data-figure="front-window"></figure>

At place 2, the 6 is smaller than the 7 but too far away. One swap can't reach it, so the 7 stays.

This is correct, but every place may scan and shift a long stretch of the list. That is O(n²) time and O(n) space, too slow for 30,000 digits with a large `k`.

## Place the smallest affordable digit, counting moves with a Fenwick tree

Moving digits is the slow part, so stop moving them. Leave every digit where it started and cross it out once it is placed. A digit that isn't placed yet is waiting.

What does a digit cost now? A placed digit has already gone ahead, so nothing has to pass it again. **The price of a digit is the number of waiting digits in front of it.**

There are only ten different digits. For each place, try them from 0 up. Look only at the first waiting copy of each, since a later copy has more digits to pass. Take the first one we can afford.

The picture below prices the same example this way. Watch the 6: it costs 2, and then only 1 once the 7 has gone.

<figure data-figure="price-walk"></figure>

### Counting without a scan

Counting the waiting digits one by one would be slow again. So keep counts for short runs of positions, called blocks.

Block `j` ends at position `j - 1`. It covers as many positions as the smallest power of two in `j`. Since 6 = 4 + 2, block 6 covers two. In code that length is `j & -j`.

The picture below adds the digits one at a time. Each digit raises the count of every block that covers it.

<figure data-figure="fill-blocks"></figure>

- **To count** the waiting digits before position `p`, start at block `p`. Add its count, step down by its length, and stop at 0.
- **To remove** the digit at position `p`, start at block `p + 1`. Lower its count, step up by its length, and stop past the end.

These blocks are a Fenwick tree, also called a binary indexed tree. The picture below places the same digits and reads each price from the blocks.

<figure data-figure="block-prices"></figure>

### Why it's correct

A smaller digit at the current place beats any gain further right, so spending swaps on it is never a mistake. The first waiting copy is the cheapest way to get that digit. Anything you could still build after taking a later copy, you can also build after taking the first.

A place is never left empty. The first waiting digit has nothing in front of it, so it always costs 0.

The usual slip is charging a digit its position in the whole string. The picture below does that on `num = "2736"` with `k = 2`.

<figure data-figure="overcharge"></figure>

It returns `"2376"`, but the answer is `"2367"`. The 2 was already in place, so the 3 never had to pass it.

### Cost

Each of the `n` places tries at most ten digits, and each price reads at most about log₂(n) blocks. Placing a digit changes about as many. So the time is O(n log n). The blocks and the lists of positions take O(n) space.
