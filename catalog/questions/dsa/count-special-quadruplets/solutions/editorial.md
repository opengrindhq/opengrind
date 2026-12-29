## Check every group of four positions

Testing one group is easy: add three numbers and compare with a fourth. The hard part is how many groups there are.

The simplest way is to try them all. Four nested loops pick `a`, `b`, `c` and `d`, each starting just after the one before. That keeps the positions in order and uses none twice.

The picture below runs this on the third example, `nums = [2, 5, 2, 1, 8]`. The grid has a blank cell for every group: the row is the pair `a, b`, the column the pair `c, d`. Each step settles one cell.

<figure data-figure="every-group"></figure>

It is correct, because every group is checked once. But it settles one cell at a time. A list of 50 numbers has 230,300 groups, and twice the length means about 16 times the work. That is O(n⁴) time and O(1) space.

## Tally pair sums as the third position moves

The rule has three numbers on one side. Move the third across:

`nums[a] + nums[b] = nums[d] - nums[c]`

Now each side has two numbers. Once `c` and `d` are fixed, we need only one fact: how many pairs before `c` add up to `nums[d] - nums[c]`? If we already hold a count for each sum, one lookup settles the whole column.

So move `c` from left to right and keep a table from each pair sum to how many pairs make it. For each `c`:

1. Set `b = c - 1`, the position that has just come free. Add every pair that ends at `b` to the table.
2. For each `d` after `c`, look up `nums[d] - nums[c]` and add its count to the answer.

The picture below runs this on the same list. Watch the sum 7. It joins the table when `c` is at position 2, and no `d` wants it then. One step later, two pairs make 7, and one lookup counts both.

<figure data-figure="sweep"></figure>

A table that finds a value by its key like this is called a hash map.

### Why nothing is missed or counted twice

Take any group that works. When `c` reaches its third position, its pair `a, b` is already in the table, because `b` is before `c`. Each pair joins once, when `c` is just after `b`. So the lookup for `c` and `d` counts the group exactly once.

The table must hold only pairs before `c`. Suppose we add the pairs ending at `c` before the lookups. Then `c` can serve as `b` too, and one position is used twice. On `nums = [1, 1, 1, 3]` that mistake returns 4, but the answer is 1.

The table must also hold counts, not just which sums were seen. On `nums = [2, 2, 2, 2, 6]`, three pairs make 4 when `c` is at position 3. Noting only that 4 was seen returns 2 in place of 4.

### Cost

Each pair `a, b` joins the table once, and each pair `c, d` makes one lookup. Both take constant time on average, so this is O(n²) time. For 50 numbers that is 1,225 additions and 1,225 lookups at most.

Numbers go up to 100, so a pair's sum is between 2 and 200. The table never holds more than 199 sums, however long the list is. That is O(1) space. Without a limit on the numbers, it could hold a sum for every pair, which is O(n²).
