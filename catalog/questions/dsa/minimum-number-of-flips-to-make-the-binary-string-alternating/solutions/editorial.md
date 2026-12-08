## Try every rotation

The string has `n` rotations. For each one, count the characters that differ from the alternating string starting with 0. Then keep the smaller of that count and `n` minus it, because the other alternating string differs at exactly the remaining positions. Keep the smallest answer seen.

This is correct, because every rotation is checked against both targets. But each rotation costs a full pass and builds a new string, so the total is `O(n^2)` time with `O(n)` space. It is too slow for the largest inputs.

## Slide a window over the doubled string

Write the string twice in a row. Each rotation of the original is a window of length `n` in this doubled string. Keep a running count of the window's mismatches with the alternating pattern that has 0 at even positions. When the window moves one step, add the character that enters and remove the one that leaves.

The other alternating string disagrees with the window at exactly the positions where this one agrees. So its count is `n` minus the running count. At every full window, take the smaller of the two. Every rotation is covered, and each step does constant work, so the total is `O(n)` time with `O(1)` extra space.

## Walkthrough of Example 1

The input is `1001`, so `n` is 4 and the doubled string is `10011001`. The pattern with 0 at even positions is `0101`. The first full window starts at position 0, and each later window moves one step right.

| Window (positions) | Characters | Mismatches | Other target | Best so far |
|---|---|---|---|---|
| 0 to 3 | 1001 | 2 | 2 | 2 |
| 1 to 4 | 0011 | 2 | 2 | 2 |
| 2 to 5 | 0110 | 2 | 2 | 2 |
| 3 to 6 | 1100 | 2 | 2 | 2 |
| 4 to 7 | 1001 | 2 | 2 | 2 |

The first window has 2 mismatches, so the best is 2. Moving to positions 1 to 4, the character `1` at position 0 leaves, a mismatch, so the count drops by one. The character `1` at position 4 enters, also a mismatch, so it rises again. The count stays at 2. Every window gives 2, and the answer is 2, matching Example 1.
