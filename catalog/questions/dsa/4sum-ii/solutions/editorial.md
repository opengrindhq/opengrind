## Try every combination

Each list offers up to 200 numbers, and any four of them might cancel out. We don't know which, and every tuple that works must be counted.

The simplest way is four nested loops. Take one number from each list, add the four, and count the tuples that make zero.

The picture below walks `nums1 = [1, 2]`, `nums2 = [3, 4]`, `nums3 = [-2, -3]` and `nums4 = [-4, -2]`. The grid has a cell for every tuple. A row holds a pair from the first two lists, a column a pair from the last two. Each step fills one row.

<figure data-figure="every-tuple"></figure>

It is correct, because no tuple is skipped. But with `n` numbers in each list there are n⁴ tuples, 1.6 billion at 200. That is O(n⁴) time and O(1) space, which is too slow.

Look at what repeats. Every row adds the same pairs from `nums3` and `nums4` again. We need one step to settle many cells.

## Count the sums of two lists

Split the four numbers into two halves. The first half is a pair from `nums1` and `nums2`, the second a pair from `nums3` and `nums4`. The total is the first half's sum plus the second's.

So a second half that sums to -5 needs a first half that sums to exactly 5. Which two numbers made that 5 doesn't matter. Only one question is left: how many first halves sum to 5?

A table can answer that in one look. It maps each sum to the number of pairs that make it. The work has two parts:

1. Add every pair from `nums1` and `nums2`, and count each sum in the table.
2. Add every pair from `nums3` and `nums4`. Flip the sign of that sum, look it up, and add its count to the answer.

The picture below runs this on the same lists. Two rows have the sum 5, so the table counts it twice. Watch the lookups at the end: each one settles a whole column. The last finds two tuples at once.

<figure data-figure="pair-counts"></figure>

Brute force added up sixteen tuples. Here four sums build the table and four lookups finish the job. A table like this, which finds a value by its key, is called a hash map.

### Why nothing is missed

Every tuple is one first half with one second half. When the second half is looked up, every first half is already in the table. So each tuple is judged exactly once, in its own column.

### Two easy mistakes

- **Remembering a sum without its count.** Two pairs with the same sum are two different tuples. On `nums1 = [1, 1]`, `nums2 = [1, 1]`, `nums3 = [-2, -2]`, `nums4 = [0, 0]`, a table of plain sums returns 4. The answer is 16.
- **Looking up the sum itself.** A second half of -2 needs a first half of 2, not another -2. On the same lists, that mistake returns 0.

### Cost

With `n` numbers in each list, each half has n² pairs. Each pair costs one table update or one lookup, which take constant time on average. So this is O(n²) time: 80,000 steps at 200 instead of 1.6 billion. The table can hold n² different sums, so it is O(n²) space.

No total goes past 2³⁰ in size, and the count is at most 1.6 billion. Both fit in a 32-bit integer.
