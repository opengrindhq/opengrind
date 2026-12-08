## Table of reachable sums

Mark every sum that some group of elements makes, from 1 up to the total. Then return the first value left unmarked. Each element updates the table from high sums down to low, so it is used at most once. This is always correct, but the table has one cell per unit of the total, which can be a billion. That makes it O(N times S) time and O(S) space. It only suits small inputs.

## Running reach

Keep `reach`: every value from 1 up to `reach` can be made. Start with `reach = 0`, which covers nothing yet.

Walk the sorted list. For each element `a`:

- If `a` is at most `reach + 1`, the old values still work, and adding `a` to each of them covers everything up to `reach + a`. Set `reach` to `reach + a`.
- If `a` is more than `reach + 1`, then `reach + 1` cannot be made. Every later element is at least `a`, so none of them can fill that gap. Stop.

The answer is `reach + 1`. The list is walked once and only one number is kept: O(N) time, O(1) space.

On the first example, `arr = [1, 3, 4, 9]`:

| Element | Reach before | Is it at most reach + 1? | Reach after |
|---|---|---|---|
| 1 | 0 | 1 <= 1, yes | 1 |
| 3 | 1 | 3 <= 2, no | stop |

The scan stops at 3, so the answer is `reach + 1 = 2`. Two cannot be made: 1 is the only element below 3, so every sum is either 1 or at least 3.
