## Compare with every value after it

Every number needs its own count, and each count looks at a different part of the list. The simplest way is to compare each number with every number after it.

The picture below does this on the first example, one comparison at a time. The green cells in a row add up to that number's count.

<figure data-figure="every-pair"></figure>

It is correct, because no later number is skipped. But 100,000 numbers make about 5 billion pairs. That is O(n²) time and O(1) extra space, which is too slow. Each number starts its search from nothing, even though its neighbour just looked at nearly the same numbers.

## Keep the values seen so far in sorted order

Walk from the right end instead. When you reach a number, you have already passed every number after it, and nothing else. So keep the passed numbers, and keep them sorted.

Then everything smaller sits at the front. A binary search finds the first place whose number is not smaller, and that place is the count. Put the new number in there and move on.

In the picture below, watch the blue numbers. They are the smaller ones, all in a block at the front.

<figure data-figure="keep-in-order"></figure>

The last step is the one to look at. The new 3 goes in before the equal 3. Searching for the place after it would count an equal number as smaller. On `[2, 2, 2]` that mistake returns `[2, 1, 0]`, but the answer is all zeros.

The search takes O(log n) steps, but the insert moves every number after that place. On a rising list each number goes in at the front and moves all the others. So the worst case is O(n²) time, with O(n) space for the sorted list.

## Count with a Fenwick tree over the values

The sorted list does more than we need. We never ask for the numbers themselves, only how many are below a value. And there are just 20,001 possible values.

So count by value. One tally for each value is easy to raise, but adding up every tally below a number could take 20,000 steps. Ready-made sums fix that. Let each block hold the count for a short run of neighbouring values.

The picture below uses the values 0 to 7. It shows what each block counts, then how the number 3 is counted and stored.

<figure data-figure="blocks"></figure>

- **To read the count up to a position,** start at that block. Step down by the block's size until you reach 0.
- **To store a number,** start at its position's block. Step up by the block's size until you pass the last block.

The size is the smallest power of two in the block's number, and the code gets it with `j & -j`. This set of blocks is called a Fenwick tree, or binary indexed tree.

### Count one number

Walk from the right as before. For each number, read the count up to the position just before its own, then store the number.

The picture below takes the last step of the walk on the first example. Watch the other 3: it is in block 4, and the read never touches block 4.

<figure data-figure="count-with-blocks"></figure>

Negative values can't be positions, so the code adds 10,001 to every value. Then −10,000 lands at position 1, and the largest value at 20,001. The blocks work the same way there, with more of them.

### Why it is correct

Each read steps to the block that ends just before the last one began. So the blocks cover every position below the number's own once, with no gap and no overlap. Only numbers to the right have been stored, so the sum is exactly the smaller numbers after it. Equal numbers sit at the number's own position, which is never read.

The offset is the other trap. Adding 10,000 instead puts −10,000 at position 0. Its block size is 0, so the store step never moves on, and the test `value-limits` never finishes.

### Cost

Each number does one read and one store, and each touches at most 15 blocks. With V possible values, that is O(n log V) time and O(V) space.
