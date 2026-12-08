## Fix a start, then try every end

A substring is fixed by two positions: where it starts, and where it stops. So go through each start position in turn. For each start, go through every stop after it, cut the string between them, and add the piece to the list.

For `cab`, the start at position 0 gives `c`, `ca` and `cab`. The start at position 1 gives `a` and `ab`. The start at position 2 gives `b`. Each start-stop pair appears once, so the list has all six pieces.

There are `N` times `N` plus 1, over 2, substrings in a string of length `N`, and cutting a piece takes time proportional to its length. Adding up the lengths gives about `N` cubed over six letters, so the cost is O(N^3) time and O(N^3) space for the output.

Nothing can do better here, because the answer itself is that large. The limits are small enough that the output is fine: at 200 letters, the list holds about 20,000 pieces.

Do not drop repeats. Two pieces that spell the same word still count once for each place they sit.
