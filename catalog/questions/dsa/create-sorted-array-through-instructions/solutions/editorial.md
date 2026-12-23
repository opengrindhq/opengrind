## Tally each value and scan both sides

Every insert asks two questions: how many numbers are smaller, and how many are larger? The answers change with each number that goes in.

We could look through the whole container each time. But the order inside it never matters. Only how many numbers of each value it holds does. So keep one tally for each value, from 1 to the largest.

Then `low` is the sum of the tallies below the new number, and `high` is the sum of the tallies above it. Pay the smaller sum, and raise the new number's own tally by one.

The picture below runs this on the last example, `[2, 6, 4, 1, 5, 4, 3]`. Watch the second 4: the first 4 sits in the box between blue and pink, so neither sum includes it.

<figure data-figure="scan-tallies"></figure>

It is correct, because each number in the container is counted once, on its own side. The slow part is the scan. With 100,000 inserts and values up to 100,000, it adds up about 10 billion tallies. That is O(n × m) time and O(m) space, where `n` is how many numbers there are and `m` is the largest value.

## Count by value with a Fenwick tree

Raising a tally is one step, but adding them up can take 100,000. We want both to be short.

So keep sums ready-made. Each block holds the count for a short run of neighbouring values. A count of "3 or less" is then a few blocks added up, and an insert raises only the blocks that include its value.

How many values does a block count? Write its number as a sum of powers of two. The smallest one is the size, called the lowest set bit, and the code gets it with `i & -i`. Block 6 is 4 + 2, so it counts two values, 5 and 6. The picture below shows every block, then one read and one insert.

<figure data-figure="blocks"></figure>

- **To read a count up to `v`,** start at block `v`. Step down by the block's size until you reach 0.
- **To insert `v`,** start at block `v`. Step up by the block's size until you pass the last block.

This set of blocks is called a Fenwick tree, or binary indexed tree.

### Two reads give both counts

`low` is the count up to `v - 1`. For `high`, read the count up to `v` and subtract it from the numbers inserted so far. Whatever isn't `v` or less must be larger.

The picture below repeats the same seven inserts. The two middle rows hold the same counts. Blue marks the boxes added up for `low`, and green the boxes added up to `v`.

<figure data-figure="count-with-blocks"></figure>

The costs are 0, 0, 1, 0, 1, 2 and 2, so the total is 6.

### Why it is correct

Each read steps from one block to the one that ends just before it. So the blocks cover every value up to `v` once, with no gap and no overlap. An insert raises every block that holds its value, so the counts stay exact.

Equal numbers are the trap. They are in the count up to `v`, so they never reach `high`. They are not in the count up to `v - 1`, so they never reach `low`. Using the count up to `v` as `low` breaks this. On `[1, 2, 2, 2, 2, 9, 9, 9, 2]`, the last 2 would cost 3, not 1.

The total can reach about 2.5 billion, more than a signed 32-bit integer holds. Add it up in 64 bits, or take the remainder after every insert.

### Cost

Each insert makes two reads and one update, and each touches at most about log m blocks. For values up to 100,000 that is at most 17. Setting up the blocks takes O(m), so the time is O(m + n log m). The blocks take O(m) space.
