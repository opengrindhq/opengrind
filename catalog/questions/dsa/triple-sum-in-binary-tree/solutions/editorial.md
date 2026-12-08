## Try every triple

Collect every value with one walk over the tree. Then check each group of three different positions. That is O(N^3) time, which is far too many checks at 1000 nodes. Space is O(N) for the list of values.

## Fix one value and search the rest

Walk the tree once and collect the values, then sort them. The question becomes: for each position `i`, is there a pair of later positions whose values sum to `x` minus the value at `i`?

For each `i`, put one pointer just after `i` and one at the last position. If the pair's sum is too small, move the low pointer up, since a larger value is needed. If it's too large, move the high pointer down. If the sum hits the target, return true. If the pointers meet, move on to the next `i`. Moving a pointer is safe. If the low value plus the current high value is too small, the low value plus any smaller high value is smaller still, so the low value cannot be part of a match for this `i`.

Walkthrough on example 1. The values sorted are 1, 3, 6, 8, 10, 14, and `x` is 18. Start with `i` at position 0, value 1. The target for the other two is 17. The low pointer sits at 3 and the high pointer at 14. 3 + 14 = 17, a match, so the answer is true.

Complexity: collecting is O(N) time. Sorting is O(N log N). The search is O(N^2), since each `i` moves the pointers at most N times. Total: O(N^2) time and O(N) space.
