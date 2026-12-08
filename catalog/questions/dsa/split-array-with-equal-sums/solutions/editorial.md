## Try every triple

Pick the three removed positions `i`, `j` and `k` and compare the four piece sums. With running totals, each piece sum takes constant time, so checking every choice is correct. But there are roughly 166 million ways to pick three positions out of 1,000, so this is O(n^3) time and O(n) space. It is too slow for the largest tests.

## Fix the middle, then match both sides

The four pieces must share one sum, so call that sum the target. For a fixed middle position `j`, the left side works only when the piece before `i` and the piece between `i` and `j` have the same sum. Each good `i` gives one target. Collect those targets in a set with one pass over the left choices.

Next sweep `k` from `j + 2` onward. The piece between `j` and `k` must be a target in the set, and the last piece must match it too. Both checks are constant time, so each middle `j` costs O(n). Over all choices of `j`, the total is O(n^2) time and O(n) space.

Walkthrough on `[2, 7, 2, 9, 2, 1, 2]`. The running totals are 0, 2, 9, 11, 20, 22, 23, 25. Take `j = 3`. The choice `i = 1` works: the piece `[2]` before it sums to 2, and the piece between `i` and `j`, which is also `[2]`, sums to 2. So the set holds 2. Now take `k = 5`. The piece between `j` and `k` is `[2]`, sum 2, and the last piece `[2]` also sums to 2. Both match the target, so the answer is True.
