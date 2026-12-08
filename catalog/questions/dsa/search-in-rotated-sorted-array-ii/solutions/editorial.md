## Scan every value

Look at each value in turn, and return true at the first one equal to the target. If none matches, return false. This costs O(n) time and O(1) space. At 5000 values it is quick, so it is correct and acceptable. It does not use the rotation at all.

## Halve the window, trimming equal ends

Keep two indices, `low` and `high`, around the part of the array that could still hold the target. Look at the middle.

- If the middle is the target, you are done.
- If the left end equals the middle, you cannot tell which half is in order. Neither end is the target, so drop the left end and try again. Each such step removes one value and keeps the target in the window.
- If the left end is smaller than the middle, the left half is in order. If the target fits between those two values, keep the left half. Otherwise keep the right.
- If the left end is larger than the middle, the right half is in order. If the target fits between the middle and the right end, keep the right half. Otherwise keep the left.

Take `[4, 5, 6, 1, 2, 3]` with target 2. The middle is 6, and the left end 4 is smaller, so the left half `4, 5, 6` is in order. The target 2 does not fit in it, so the window moves to the right: `low` becomes 3. The window is now `1, 2, 3`, the middle is 2, and the target is found.

When values are all different, each step halves the window, so the time is O(log n). With repeats, a long run of equal values can force one step per value, so the worst case is O(n). Space is O(1).
