## Add up every split

A large element at one end may have to go, because a small one hides behind it. So we can't judge an end by its own value.

But the order of the removals doesn't change what is left. Only one thing does: how many of the `k` come from the front. If 2 come from the front, the other `k - 2` come from the back.

So try every count from 0 to `k`. Add up what stays each time, and keep the largest sum.

The picture below does this for `arr = [6, 1, 8, 3, 5, 4, 2]` with `k = 3`. Each row of the grid is one split. Watch the blue elements, the ones that stay.

<figure data-figure="every-split"></figure>

It is correct, because every way to remove `k` elements is one of these splits. But there are `k + 1` splits, and each adds up `n - k` elements. That is O(k · (n − k)) time and O(1) space. With 10,000 elements and `k = 5,000`, it is about 25 million additions.

Most of them are repeated. Two neighbouring rows share all but one of their blue elements, and we add the shared ones up again.

## Slide the block that stays

In every row of that grid, the elements that stay sit side by side. There are always `n - k` of them. **So removing from two ends is the same as choosing one block of `n - k` elements to keep.**

A block is easy to move. Slide it one place right: one element enters, one leaves, and the rest stay. Add the one that enters, subtract the one that leaves, and you have the new sum. This is a sliding window of fixed size.

The picture below uses the same grid. The first block is added up in full. After that, watch how few elements each step reads, and which row turns green.

<figure data-figure="slide"></figure>

The best block is 8 + 3 + 5 + 4 = 20. It starts at position 2, so two elements go from the front and one from the back.

### Why nothing is missed

A block that starts at position `start` leaves out `start` elements before it and `k - start` after it. That is exactly one split. The window visits every start from 0 to `k`, so it covers every split.

When `k` equals `n`, the block is empty. Its sum is 0 and stays 0, because the same element enters and leaves. When `k` is 0, the block is the whole array and never moves. Neither needs a special case.

### The traps

**Removing the smaller end each time.** This is the first idea most people have. The picture below runs it on the same array.

<figure data-figure="smaller-end"></figure>

It keeps 18, not 20. The 6 has to go first to reach the 1.

**Stopping one split early.** The last split takes all `k` from the front, so the loop must include `start = k`. On `[1, 2, 3, 9, 9]` with `k = 2`, a loop that stops at 1 returns 14. The answer is 21.

**A sum that doesn't fit.** Up to 10,000 elements of 1,000,000 add up to 10 billion. That is too big for a 32-bit integer, so C++ and Java need a 64-bit one.

### Cost

The first block reads `n - k` elements. Then there are `k` slides, each with one addition and one subtraction. Together that is O(n) time. Only a few numbers are kept, so the space is O(1).
