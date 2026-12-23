## Dynamic programming

Skipping every dish rated below zero looks right, but it can lose points. A bad dish served first makes every good dish later, and later dishes score more. So we have to decide which bad dishes are worth it.

Trying every group of dishes works, but `n` dishes make 2^n groups. The order, at least, is easy. Once the dishes are chosen, serve them from lowest rating to highest. If a higher one came just before a lower one, swapping the two would raise the total.

So sort from lowest to highest and take the dishes one at a time. Each is either skipped or served last. If it is served at time `t`, then `t - 1` dishes came before it, and only their best score matters. Let `dp[t]` be the best score for exactly `t` dishes so far. This is a 0/1 knapsack, where each item is used at most once.

Step through the picture, which has dishes rated -20, 1 and 3. Each row adds a dish, and the purple cell is being filled. The blue cell is the best score with one dish fewer. The orange cell is the score without the new dish.

<figure data-figure="best-for-count"></figure>

Every way to serve `t` dishes either ends with the new dish or leaves it out. Both are compared, so nothing is missed.

The code keeps one row and fills it from right to left. Going left to right, `dp[t - 1]` would already include the new dish, so one dish could be served twice. On `[-20, 1, 3]` that mistake returns 18, but the answer is 7.

There are `n` dishes and up to `n` counts for each, so this is O(n²) time. The row takes O(n) space.

## Greedy accumulation

Look at what one more dish does. Put it in front of the dishes already chosen. It is served at time 1, and every other dish moves one time later. So each chosen dish counts once more, and the new one counts once. The total changes by the sum of all their ratings, the new one included.

That sum is easy to keep. It also says which dish to add: the highest-rated one left. For any number of dishes, the best choice is the highest-rated ones, because swapping in a higher rating never lowers the total.

So sort from highest to lowest and add dishes while the running sum stays above zero.

Step through the picture, which runs `[-5, 3, -7, -1, 2]`. Each step writes one row holding every dish chosen so far. Watch the row for -1: its own rating is negative, but the row still sums above zero.

<figure data-figure="one-more-row"></figure>

Read a column downwards to check it. The dish rated 3 stands in three rows, and it is served at time 3.

Stopping at the first sum of zero or less is safe. The dish that brought the sum down to zero or less is rated zero or less itself. The dishes left are rated no higher, so later sums can't rise again.

Two shortcuts fail:

- Serving only the dishes rated above zero gives 16 on `[-2, 6, 4]`. Adding -2 in front makes it 24.
- Serving every dish gives -9 on `[-20, 1, 3]`. Leaving out -20 makes it 7.

If every rating is negative, the first sum is already below zero. The loop stops at once and returns 0.

Sorting takes O(n log n) time and the loop takes O(n). The loop keeps two numbers, so it uses O(1) space. The sort may use up to O(n) more, depending on the language.
