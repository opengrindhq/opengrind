## Compare every pair of positions

Equal numbers can sit anywhere in the list, and one number can belong to many pairs.

The simplest way is to check them all. Take each position in turn, and compare its number with the number at every later position. Each match is one pair. Looking only at later positions means no pair is counted twice.

The picture below walks the first example, `nums = [4, 2, 4, 4, 9]`. The grid beside the list has a cell for every pair: the row is the earlier position, the column the later one. Equal numbers turn the cell green. Different numbers cross it out.

<figure data-figure="compare-all"></figure>

It is correct, because no pair is skipped. But each comparison settles only one cell. A list of n numbers has `n × (n - 1) / 2` cells, so this is O(n²) time and O(1) space. With 100 numbers that is 4,950 comparisons, which is quick. With a million numbers it would be about 500 billion.

## Count the numbers already seen

Look at the last 4 in the example. Two 4s come before it, so it is the later half of two pairs. We don't need to know where those 4s are, only how many there are.

So a number's share of the pairs is the number of earlier copies of it. Keep a count for each number as you go, and one look gives that share.

Walk the list once. For each number:

1. Read how many copies have come before. If the number is new, that is 0.
2. Add that count to the total.
3. Raise the number's count by one, and move on.

The picture below runs this on the same list. Watch the grid: one look now settles a whole column. Then read the row of earlier copies under the list. The shares, 0, 0, 1, 2 and 0, add up to the answer, 3.

<figure data-figure="count-copies"></figure>

Finding a count by its number like this uses a hash map, a table that finds a value by its key. Here the key is the number and the value is its count.

### Why nothing is missed

Every pair has an earlier position and a later one. When the walk reaches the later one, the earlier one is already in the count. So each pair is added exactly once, in the later position's column.

The order matters: add first, then raise the count. If the count goes up first, every number pairs with itself. On `nums = [8]` that mistake returns 1, but the answer is 0.

Counting how many numbers repeat is another near miss. In `[6, 6, 6, 6, 6]` only one number repeats, but the five copies make 0 + 1 + 2 + 3 + 4 = 10 pairs.

### Cost

Each number needs one read and one write of its count. Both take constant time on average, so this is O(n) time. The table holds one count for each different number, up to n of them, so it is O(n) space.
