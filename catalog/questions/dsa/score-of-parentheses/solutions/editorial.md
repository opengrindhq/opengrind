## Split into groups and recurse

Read the string from the left and keep a depth count. Each time the depth returns to zero, a top-level group has ended. A group that is just `()` is worth 1. Any other group is a pair around a balanced inside, so its score is twice the score of the inside, found by the same rule applied again.

Each level of recursion slices the string, so the work can add up to O(n^2) on a string of n characters. At 50 characters, that is nothing, so this is a correct and sensible first answer.

## Count bare pairs by their depth

The score is a sum over bare pairs. A bare pair that sits under d wrapping pairs is doubled d times, so it is worth 2 to the power d. The walk needs only the depth. Going left to right, an opening bracket adds one to the depth. A closing bracket takes one away, and if the bracket before it was an opening bracket, the two form a bare pair. Add 2 to the power of the depth at that point.

Walk through example 2, `(()(()))`. The first bare pair is at depth 1, so it adds 2. The second bare pair is at depth 2, so it adds 4. The total is 6, which matches the recursion: the outer pair wraps 3, and 2 times 3 is 6.

The walk reads each character once and keeps two numbers, so it takes O(n) time and O(1) extra space.
