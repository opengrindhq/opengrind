## Try every order of a

You may put `a` in any order, and each order gives its own total. Nothing says yet which order is best.

So try them all. For each order, multiply it with `b` position by position and add the products. Keep the smallest total. The picture below does this for the first example, whose three values have 6 orders.

<figure data-figure="every-order"></figure>

It is correct, because no order is skipped. But `n` values have `n!` orders: 24 for 4 values, and over 3 million for 10. Each order takes `n` steps to add up. That is O(n! × n) time, and O(n) space for the current order. The largest input has 100,000 values, so this can't work there. We need a reason to skip most orders.

## Pair small with large

Read a product as repeated adding: `8 * 9` adds the 8 nine times. So each value of `b` says how many times its partner from `a` is added.

A large `b` value repeats its partner many times, so that partner should be small. The picture below tests this on values from Example 4. The 8 and the 3 trade the partners 5 and 2, and each column is a value added once.

<figure data-figure="trade"></figure>

Both groups of columns change by the same height, the gap between the two `a` values. More columns drop than rise, because the larger `b` value has more of them. In symbols, with `x < X` from `a` and `y < Y` from `b`, the trade saves `(X - x) * (Y - y)`. That is never negative. If the two `a` values are equal, or the two `b` values are, it saves 0.

So the largest `b` value takes the smallest `a` value. The next largest takes the next smallest, and so on. Sort `a` from smallest to largest, and a copy of `b` from largest to smallest. Then multiply them position by position.

Watch the grid of meetings in the picture below. Each step picks one cell and rules out the rest of its row and column.

<figure data-figure="pair-off"></figure>

`b` itself never moves. Its sorted copy only tells us who meets whom. Put back in `b`'s own order, `[2, 9, 1, 5]`, this pairing makes `a` into `[6, 3, 8, 4]`.

### Why no other order is smaller

Take any order with the smallest total. If the largest `b` value doesn't have the smallest `a` value, trade to give it that one. The total doesn't go up. Now set that pair aside and do the same with the values left. We end at our pairing, and the total never rose. So our pairing is a best one too.

This is an exchange argument: change a best answer into ours, one safe swap at a time.

Two near misses:

- Sorting both lists the same way puts big with big, which gives the largest total. With `a = [1, 3, 6, 10]` and `b = [2, 4, 7, 9]` it returns 146, but the answer is 74.
- Sorting only `a` ignores that `b` is in no special order. With `a = [4, 1, 3, 2]` and `b = [2, 9, 1, 5]` it returns 43, but the answer is 29.

### Cost

Sorting the two lists takes O(n log n) time, and the one pass after it takes O(n). The two copies take O(n) space. Keep the total in a 64-bit integer, since it can reach `10^13`.
