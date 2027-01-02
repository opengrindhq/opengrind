## Try every split, fewest first

Any number above 1 can be halved, and so can its halves. The hard part is choosing which one to halve.

First, a quick answer. Halving never changes the total of the list. If that total is below the target, the answer is -1. Otherwise some answer exists, because we could always halve everything down to 1s.

Now check whether a list can make the target. Go from the biggest number down and take each one that still fits. This works for powers of two. Suppose 8 fits but we make that part from smaller numbers. Some of them add up to exactly 8, so the 8 can take their place.

If the starting list fails, build every list one split away and check those. Then try two splits, then three. Searching one level at a time like this is called breadth-first search.

The picture below runs it on the first example. Watch the rows: a row is finished before the next one starts.

<figure data-figure="split-by-split"></figure>

The first list that works used the fewest splits, so the answer is right. But one 2^30 with a target of 1 needs 30 splits. The number of lists grows exponentially with the splits, in time and in space. We need to know which number to halve without trying them all.

## Count the powers and carry upwards bit by bit

Write the target in binary. Each 1 is a power of two it is made of: 47 is 32 + 8 + 4 + 2 + 1. So the job is to supply those sizes.

Count the copies we have of each power, then go from the smallest size up. Three things can happen.

- **The size is needed and we have a copy.** Use one.
- **Spare copies are left.** No smaller size is waiting for them. Every two spares join and count as one number of the next size. This costs nothing, since we only choose both together.
- **The size is needed and we have none.** Find the nearest bigger size with a copy and halve it down, one split per level. Each level leaves one spare on the way, and the last split makes two copies.

The picture below walks the same example, `[1, 16, 1, 32, 1]` with a target of 47. Watch the bottom row of counts. Copies move left when they join, and right when a bigger number is halved.

<figure data-figure="smallest-up"></figure>

### Why the nearest one is the best to halve

Say we need a 4, and the bigger numbers are 16 and 32. Halving the 16 takes 2 splits and leaves 32, 8, 4, 4. Halving the 32 takes 3 and leaves 16, 16, 8, 4, 4.

With that same third split, the first way can turn its 32 into 16, 16. Then the two lists are identical. So starting from the nearest number is never worse, and it may save the extra split.

Joining spares matters too. With `nums = [1, 1, 2]` and a target of 4, the two 1s count as a 2, and the two 2s as a 4. The answer is 0. Without joining, no 4 is ever found and the code returns -1.

### Cost

Counting the numbers takes O(n) time. The walk visits each power at most a constant number of times, and there are about log m powers, where m is the largest number or the target. That gives O(n + log m) time. The counts fit in a fixed list of 65 places, so the extra space is O(1).
