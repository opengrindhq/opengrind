## Try every pair of positions

Take each position `i` and compare `arr[i]` with the double of every other position `j`. The first match settles the answer. The check is simple and correct. It compares every pair, so it takes O(n^2) time, with O(1) extra space. With at most 500 values, that is about a quarter of a million comparisons, which is fast enough, so this is a fine first answer.

## Remember the values seen so far

Walk the array once, keeping the values already passed in a set. When a value `x` arrives, the matching partner, if there is one, is either already in the set or will never come.

Two cases cover every pair. If the double came first, then `2 * x` is in the set. If the half came first, then `x` is even and `x / 2` is in the set. Checking both is what catches a pair whichever value comes first.

This takes O(n) time and O(n) space. The evenness check matters, because integer division of an odd number would turn 3 into 1 and find a false pair.

For `[1, 9, 6, 13, 4, 3]`, nothing matches until the 3. Its double, 6, is already in the set, so the answer is true.
