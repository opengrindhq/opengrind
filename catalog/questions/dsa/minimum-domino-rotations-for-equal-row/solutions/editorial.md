## Try the two numbers on the first domino

Each domino can be turned or left alone. That is two choices per domino, so `n` dominoes have `2^n` patterns of turns. Twenty dominoes already have over a million, so we can't try them all.

Choose the final number instead. Suppose it is `x`. Then every domino must show `x` in the finished row. A turn only swaps a domino's two halves, so `x` must be on one of them from the start.

That holds for the first domino too. It has only two halves, so **the final number is one of the two numbers on the first domino**. The other numbers need no check.

Now take one of the two and call it `x`. Look at each domino once:

- **`x` is on neither half.** No turn can bring it up. Rule out `x` and stop.
- **`x` is only at the bottom.** The top row needs this domino turned. The bottom row doesn't.
- **`x` is only on top.** The bottom row needs it turned. The top row doesn't.
- **`x` is on both halves.** Neither row needs a turn.

So keep two counts, one for making every top `x` and one for making every bottom `x`. If no domino rules out `x`, the smaller count is its cost.

The picture below runs this on the third example. Watch the number 5 fail on domino 2, which shows 6 twice. Then watch the two counts grow separately for 6.

<figure data-figure="two-numbers"></figure>

### Why it's correct

No possible number is skipped, because the final number must be on the first domino. The counts can't be beaten either. For a chosen number and row, each counted domino must be turned, and turning the others would not help.

Sometimes both numbers survive. Then every domino holds the same two numbers, one on each half. Making all tops one of them makes all bottoms the other, so both numbers cost the same. The code still compares them, which is harmless.

### What goes wrong

- **Trying only the first top.** On `tops = [1, 1, 2]` and `bottoms = [2, 2, 2]`, the number 1 fails on the last domino. But the bottom row is already all 2, so the answer is 0, not -1.
- **Counting without checking.** On `tops = [1, 2]` and `bottoms = [3, 4]`, one top differs from 1. That looks like one turn, but the second domino has no 1 to bring up. The answer is -1.
- **Counting for the top row only.** On `tops = [5, 1, 2, 3]` and `bottoms = [1, 5, 5, 5]`, making every top 5 takes 3 turns. Making every bottom 5 takes 1.

### Cost

There are at most two numbers to check, and each check reads every domino at most once. That is O(n) time. We store a few counters and no lists, so it is O(1) space.
