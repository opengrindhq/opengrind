## Sell the most valuable ball, one at a time

Selling a ball makes the next one of that colour cheaper. So you keep having to ask which colour to sell from now.

Write a price on every ball. A colour with 4 balls sells them for 4, 3, 2 and 1, in that order. Now each sale takes the highest price on offer. That never hurts, because it lowers no other colour's price.

The picture below runs this on the first example. Watch which prices are gone at the end.

<figure data-figure="one-by-one"></figure>

To find the highest price fast, keep the counts in a max-heap, a structure that hands out its largest item first. Take the top count, add it to the total, and put it back one smaller. Python's heap hands out the smallest item, so the Python code stores negative counts.

This is correct, but it does one heap step for every ball. Building the heap and selling takes O((m + orders) log m) time for m colours, and O(m) space. The orders can reach a billion, which is too slow.

## Search for the cut-off price, then add up

Look at the last step again. Everything above 3 was sold, and one ball at 3. The sales are always the highest prices of all the balls together. So one line decides them: sell every ball priced above it, and fill the orders left over at the line.

We need the lowest line with no more balls above it than there are orders. This line is the cut-off price. The picture below counts the balls above each line.

<figure data-figure="one-line"></figure>

Raising the line only loses balls. So one count settles a whole side.

Keep `low` and `high` around the lines still possible, and count the balls above the middle one, `mid`.

- If they fit in the orders, no higher line is the lowest. Move `high` onto `mid`.
- If there are too many, every lower line has too many as well. Move `low` to `mid + 1`.

The code calls them `lo` and `hi`. Halving a range of possible answers like this is binary search on the answer.

<figure data-figure="halve-lines"></figure>

### Counting fast

Going through every colour for each line would work, but we can do less. Sort the counts, and store the sum from each colour to the end. These are suffix sums. A second binary search finds the first colour with more than `t` balls. Every colour from there on has exactly `t` balls priced `t` or below.

The picture below counts the same three lines this way.

<figure data-figure="count-above"></figure>

### Adding up

The prices one colour sells are a run of numbers, from one above the line up to its count. Such a run adds up to (first + last) × how many ÷ 2. From 4 to 6, that is (4 + 6) × 3 ÷ 2 = 15.

<figure data-figure="add-up"></figure>

### Why it's correct

The line is the lowest that fits, so a line one lower has too many balls above it. Those extra balls are the ones priced exactly at the line. So there are always enough of them for the orders left over. If the whole stock is sold, the line is 0 and nothing is left over.

### Traps

Don't forget the orders left over. In `trap-leftover`, the counts are 2 and 5 with 4 orders. The balls above the line sell for 12, and one more ball at 2 makes 14.

Take the modulo at the end, and use 64-bit numbers. A total can reach almost 10^18. JavaScript needs `BigInt` for these sums.

### Cost

Sorting m colours takes O(m log m). The search halves a range as large as the largest count, about 30 times for a billion. Each count takes O(log m). So the time is O(m log m + log(max count) × log m). The sorted counts and their sums take O(m) space.
