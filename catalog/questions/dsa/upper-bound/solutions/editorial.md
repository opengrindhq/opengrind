## Scan from the left

The list may hold many copies of `x`, or none. Either way, we want the first position where the values get past `x`.

The simplest way is to walk from the left and stop at the first value greater than `x`. If there is none, return the length.

The picture below walks the fourth example, with `x = 4`. The lower row holds every answer the question could have. Watch how many of them one look crosses out.

<figure data-figure="scan"></figure>

This is correct, because the values before the stop were all looked at. But each look rules out only one answer, so 100,000 values can take 100,000 looks. That is O(n) time and O(1) space. The scan never uses the fact that the list is sorted.

## Binary search for the first value greater than x

Ask one question of every value: is it greater than `x`? The list is sorted, so the answers go from no to yes once, and never back. The picture below colours no orange and yes blue. We are looking for the first blue cell.

<figure data-figure="one-change"></figure>

So one look settles a whole side. If a cell is orange, every cell before it is orange. If it is blue, every cell after it is blue.

That is why we look at the middle. Keep `low` and `high`, the first and last answers still possible. If the middle value is greater than `x`, move `high` to the middle. If not, move `low` just past it. This is binary search, and the position it finds is called the upper bound of `x`.

The picture below runs it on the same example. Compare its lower row with the scan's.

<figure data-figure="halve"></figure>

Three looks do the work of the scan's six.

### Why the two moves differ

An orange middle can't be the answer, so `low` goes past it. A blue middle can be the answer, so `high` stops on it. In the picture, the second look lands on the 8 and keeps it. That turns out to be the answer.

### Why it's correct

Every value before `low` is known to be at most `x`. Every value from `high` on is known to be greater. When the two meet, no value is unknown, so `low` is the first one that is greater.

The loop always ends. The middle is rounded down, so it is always less than `high`. Whichever way the look goes, at least one answer is crossed out.

### When no value is greater

A list of 3 values has 4 possible answers, because the length is one of them. So `high` starts at the length, not at the last index. The picture below looks for a value greater than 5 in `[1, 2, 3]`.

<figure data-figure="past-end"></figure>

If `high` started at the last index, the search would return 2 here. The test `none-greater` catches that.

### The trap: equal is not greater

Writing `>=` in place of `>` colours the copies of `x` blue. The search then finds the first copy of `x`, not the first value after the copies. On `duplicate-target`, which is `[1, 2, 2, 2, 3]` with `x = 2`, it returns 1 instead of 4.

That other search is useful too. It finds the lower bound, the first value that is at least `x`.

### Cost

Each look removes about half of the answers still possible. So 100,000 values need at most 17 looks, which is O(log n) time. Only a few numbers are stored, so space is O(1).
