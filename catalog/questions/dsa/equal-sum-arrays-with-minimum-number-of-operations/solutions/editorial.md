## Search for the most room each time

There are many values to change and many numbers to change each one to. But only one thing matters: the gap between the two sums. Each change should close as much of it as it can.

The array with the smaller sum should grow, and the other should shrink. So each value has one helpful direction. In the smaller array, a value `x` can go up to 6, which closes `6 - x`. In the larger one, it can go down to 1, which closes `x - 1`. Call that number the value's room.

Suppose we change the values in the order listed. The picture below does that on the fourth example, where the sums are 7 and 19. Watch the gap after the first change.

<figure data-figure="listed-order"></figure>

The first change closed only 2, but it cost a whole operation. Every change costs the same, however far it moves a value. So we should always change the value with the most room.

Now look at all the values before each change. The picture below starts again on the same arrays. Watch which value moves first.

<figure data-figure="scan"></figure>

### Why it is the fewest

Take any number of changes, say 2. The most that 2 changes can close is the 2 biggest rooms added together. If those leave the gap open, no other 2 changes can close it.

We also never overshoot. The last value can stop partway, at exactly the number that makes the sums equal. If every room is used up and the gap is still open, the answer is -1.

### Cost

Let `n` and `m` be the two lengths. Each change looks at all `n + m` values, and there can be that many changes. That is O((n + m)²) time. With 100,000 values in each array, it is too slow. The list of rooms takes O(n + m) space.

## Spend the biggest moves first

The search repeats the same work: it looks through the whole list for the biggest room. But a room is always a number from 0 to 5. With 200,000 values, a great many of them share the same room, and it makes no difference which of those we change.

So don't keep a list of rooms. Count how many values have each one. Six counters are enough, and the biggest room left is the last counter that isn't zero.

The picture below counts the same arrays, then spends. Watch the counters fill, then empty from the right.

<figure data-figure="count"></figure>

The code spends all the 5s, then the 4s, and so on down to 1. It stops when the gap is zero or below. Below zero means the last value had more room than it needed, so it stops partway.

Taking the change that helps most at each step is called a greedy algorithm. It is safe here for the reason above: no other set of the same size closes more.

### Where a near miss goes wrong

Taking values in the order listed fails on `nums1 = [1]` and `nums2 = [2, 6]`. The gap is 7. That order closes 5, then 1, then the last 1, which makes 3 changes. Closing 5 with the 1 and the rest with the 6 takes 2.

The other slip is forgetting to check which sum is smaller. On `nums1 = [6, 6, 6, 6]` and `nums2 = [1]`, the gap then comes out negative. The code stops at once and returns 0, but the answer is 5.

### Cost

Adding up and counting pass over each array a fixed number of times. The spending makes at most one change for each value. That is O(n + m) time. Six counters and a few numbers take O(1) space.
