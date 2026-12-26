## Check every pair

The value that completes a pair can sit anywhere in the array, and it can turn up many times. Every copy of it makes one more pair.

The simplest way is to try them all. Take each position, add its value to every later one, and count the sums that equal `target`. Looking only at later positions means no pair is counted twice.

The picture below walks the first example, `nums = [1, 5, 7, -1, 5]` with target 6. The grid has a cell for every pair: the row is the earlier position, the column the later one.

<figure data-figure="every-pair"></figure>

It is correct, because no pair is skipped. But each sum settles only one cell. An array of 100,000 values has about 5 billion pairs. That is O(n²) time and O(1) space, which is too slow.

## One partner for each value

Take one value, say 7. With target 6, only -1 can finish its pair. Every value has exactly one partner: the target minus the value.

So there is no need to add 7 to each value before it. One question is enough: how many copies of -1 came earlier? A table from each value to its copies so far answers that in one look.

Walk the array once. For each value:

1. Work out its partner, `target - x`.
2. Look the partner up in the table, and add its number of copies to the answer. If it isn't there, that is 0.
3. Then add the value itself to the table.

The picture below runs this on the same array. Watch the grid: each look settles a whole column, not one cell.

<figure data-figure="partners"></figure>

A table that finds an entry by its key like this is called a hash map.

### Why the count is right

Every pair has an earlier position and a later one. When the later one looks, the earlier value is already in the table. When the earlier one looked, the later value wasn't there yet. So each pair is counted exactly once.

### When a value is its own partner

With target 4, a 2 needs another 2. The order of steps 2 and 3 now matters. If a 2 joined the table before looking, it would find itself. On `nums = [5]` with target 10, that gives 1 instead of 0.

The picture below runs the second example, four 2s with target 4.

<figure data-figure="own-partner"></figure>

Another idea counts all the copies first, multiplies each value's copies by its partner's, and halves the total. It breaks here too. On `[2, 2, 2]` with target 4 it works out 3 × 3 = 9, but three of those match a position with itself. Halving gives 4 when rounded down, and the answer is 3.

### A set is not enough

It is tempting to remember only which values came by, not how many copies. The picture below tries it on `nums = [1, 1, 2]` with target 3.

<figure data-figure="copies-lost"></figure>

### Cost

Each value takes one look and one update of the table. Both take constant time on average, so this is O(n) time. The table holds one entry for each different value, so it is O(n) space.

If all 100,000 values are equal and pair with each other, the answer is almost 5 billion. That doesn't fit in 32 bits, so keep the count in a 64-bit integer.
