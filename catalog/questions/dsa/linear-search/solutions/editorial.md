## Scan from the front

Look at the positions in order, starting at 0. At each one, compare the value with the target. The first time they match, that position is the answer, so return it right away. If the loop finishes without a match, the target isn't in the list, so return -1.

Stopping at the first match is what makes the answer the first occurrence. The list is not sorted, so there is no shortcut: each position may need checking, and no position needs checking twice.

Walk through `nums = [5, 3, 8, 1]` with target 8. Position 0 holds 5, not a match. Position 1 holds 3, not a match. Position 2 holds 8, a match, so the answer is 2. Now the same list with target 7: all four positions are checked, none match, and the answer is -1.

Complexity: O(n) time, where n is the length of the list, and O(1) extra space. Every position is visited at most once, and an unsorted list gives no way to skip any of them in the worst case.
