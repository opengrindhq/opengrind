## Scan both lists for every value

Each value is placed by two counts: how many greater values are in `arr1`, and how many are in `arr2`. Every placement changes one of the lists, so the counts can't be worked out in advance.

The simplest way is to follow the rule as written. For each new value, look through both lists and count the greater ones. Compare the counts, break a tie by length, and add the value to its list.

The picture below runs this on the last example, `[40, 900, 15, 3, 15, 22, 71]`. Blue values are greater than the new one. Watch the second 15: the first 15 is equal, so it isn't blue.

<figure data-figure="scan-lists"></figure>

It is correct, because it does exactly what the question says. But each step looks at every value already placed. With 100,000 values that is about 5 billion looks. That is O(n²) time, and O(n) space for the two lists.

## Count bigger values with a tree per list

One step adds one value to one list. Nearly everything the next scan counts was counted before.

Turn the count around. The values greater than `x` are the whole list, minus the values at or below `x`. We know the length already. So each list only has to answer one thing: how many of its values are at or below `x`?

### Swap values for positions

Values go up to a billion, but only the ones in `nums` are ever compared. Sort the different values, and give each one its position in that order, from 1. Equal values share a position, and a greater value always has a later one. This is called coordinate compression.

### Keep counts in blocks

One counter per position is quick to raise but slow to add up. So keep some sums ready-made. A block holds one count for a short run of neighbouring positions.

How many positions does a block count? Write its number as a sum of powers of two. The smallest one is the size, and the code gets it with `block & -block`. The picture below shows every block, then one read and one new value.

<figure data-figure="blocks"></figure>

- **To count the values at or below `x`,** start at the block numbered with its position. Step down by the block's size until you reach 0.
- **To add `x`,** start at the same block. Step up by the block's size until you pass the last block.

This set of blocks is called a Fenwick tree, or binary indexed tree. Keep one for each list.

The picture below repeats the same five placements. Watch the blue boxes: both trees are read at the same blocks. Then only the list that took the value has blocks that go up.

<figure data-figure="count-with-blocks"></figure>

### Why it is correct

Each step of a read moves to the block that ends just before the one it left. So the blocks cover every position up to `x` once, with no gap and no overlap. Adding a value raises every block that counts its position, so each tree always matches its list.

Equal values are the first trap. They share a position, so they fall in the "at or below" count and never count as greater.

The tie is the second. On `[1, 2, 3, 5]`, the 5 has no greater value in either list. By then `arr1` holds 1 and 3, so the 5 belongs in the shorter `arr2`. Sending every tie to `arr1` gives `[1, 3, 5, 2]` instead of `[1, 3, 2, 5]`.

### Cost

Sorting the values takes O(n log n). Each placement makes two reads and one update, and each touches at most about log n blocks. For 100,000 values that is at most 17. So the time is O(n log n). The positions, the lists and the two trees take O(n) space.
