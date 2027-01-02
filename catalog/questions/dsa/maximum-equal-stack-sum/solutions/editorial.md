## Rebuild the others to match

We can lower any stack, but every removal changes only one of the three sums. It isn't clear which stack to touch, or how far to take it down.

One thing helps. Items leave from the top, so the bottom items always stay. A stack can only stop at the sum of its first few items. In the second example, `stack1 = [5, 1, 4]` can stop at 0, 5, 6 or 10.

So try each of those sums in turn. For each one, build the other two stacks up from the bottom until they reach it. If both land on it exactly, all three can share that sum. Items are positive, so the sums we try keep growing, and the last one that works is the largest. If none works, the answer is 0, with every stack empty.

The picture below does this on the second example. The grid has a column for every sum, and a green cell shows where each stack stands. Watch for three green cells in one column.

<figure data-figure="rebuild"></figure>

It is correct, because every sum the first stack can stop at is tried. But each try builds the other two again from nothing. With three stacks of 100,000 equal items, that is about 10 billion additions. The time is O(n²) for `n` items, which is too slow. The space is O(1).

## Remove from the largest sum

Look at the three full sums in the same example: 10, 10 and 11. Can the shared sum be 11? No. The first two stacks are at 10, and removing items never raises a sum.

That holds at every moment: **no shared sum can be above the smallest of the three sums.** So while the sums differ, the stack with the largest sum is too high. Its top item has to go, whatever the answer turns out to be.

So remove that one item, compare the three sums again, and repeat until they are equal.

The picture below runs this. Every column above the smallest sum is crossed out, because the three can't share it. Watch the green cell furthest to the right move left, until all three are in one column.

<figure data-figure="bring-down"></figure>

Every step makes a choice from the current sums alone and never takes it back. That is called a greedy approach.

### Why nothing is missed

Could we remove an item that the best answer keeps? Only if the answer were as high as the stack we cut. But that stack's sum was above the smallest sum, and no shared sum can be. So every item we remove is one that any shared sum must lose. The first time the three sums are equal, nothing larger was possible.

The loop always ends. At worst all three stacks are empty, and their sums are all 0. The first example ends that way.

The size of the top item is no guide. Take `[3, 3, 3]`, ten 1s and `[9]`, with sums 9, 10 and 9. Removing the largest top item throws away the 9, and that version ends at 0. Only the stack of ones is too high. Removing a single 1 from it gives the answer, 9.

### Cost

Adding up the stacks reads each item once. After that, each step removes one item, and no item is removed twice. Each step compares only three sums. So the time is O(n), where `n` is the number of items in all three stacks.

We keep three sums and the position of each stack's top, so the space is O(1). The stacks themselves are never changed.
