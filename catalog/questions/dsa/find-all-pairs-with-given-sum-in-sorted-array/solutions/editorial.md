## Check every pair

Finding one pair is not enough here. We need every pair of positions, and repeated values can make the same pair of values many times.

The simplest way adds up every pair. Take each position with every position after it, and keep the pair when the sum equals the target.

The picture below does this on the second example. The grid has one cell for each pair of positions. Each sum settles one cell.

<figure data-figure="every-pair"></figure>

It is correct, because each pair of positions is added exactly once. Starting `j` at `i + 1` matters: a position can't pair with itself. But 100,000 values make about 5 billion pairs. That is O(n²) time, and O(1) space beyond the answer. It also never uses the fact that the list is sorted.

## Two pointers from both ends

In a sorted list, one sum can rule out many pairs. Add the smallest and the largest value.

- **Too small?** The smallest value already has its largest partner. No other partner can help, so drop the smallest value.
- **Too big?** The largest value already has its smallest partner. Drop the largest value.

Repeat with what is left. This is called two pointers: `left` starts at the first value, `right` at the last, and they move toward each other.

The picture below walks the first example. Watch the grid: a sum that misses settles the rest of a row or a column, not one cell.

<figure data-figure="walk-in"></figure>

There were 21 pairs, and five sums settled them all.

### When values repeat

After a match, it is tempting to keep one pair and move both pointers in by one. The picture below tries that on the list 2, 2, 5, 5, 5, 7, 7 with target 7.

<figure data-figure="skips-copies"></figure>

It returns two pairs, but there are six. Each 2 pairs with all three 5s. So a match must take every copy of both values at once.

Equal values sit next to each other in a sorted list, so counting copies is a short scan from each pointer. Two cases follow:

- **The two values differ.** Every copy of one pairs with every copy of the other. Multiply the two counts.
- **The two values are equal.** Then everything between the pointers is that same value. With `count` copies, any two make a pair, so there are `count × (count - 1) / 2`. The walk is over.

The picture below shows both cases. The first makes a square of green cells, the second a triangle.

<figure data-figure="repeats"></figure>

The equal case needs its own branch. Without it, the code would count the same block from both sides and multiply it by itself. On the second example, that gives nine pairs instead of three.

### Why nothing is missed

A value is dropped for one of two reasons. Either its best possible partner has failed, or all its matching pairs have been written down. So no pair can disappear without being counted. No pair is counted twice, because a dropped value never comes back.

### Cost

Each sum drops at least one value, and each scan passes only copies that are about to be dropped. That is O(n) work. Writing the answer takes one step per pair, so the total is O(n + output) time. Apart from the answer, we keep only a few numbers, which is O(1) extra space.
