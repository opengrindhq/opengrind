## Search every subset on each call

Each call can find the next combination from scratch. Look at every subset of the letters (with 15 letters there are 32,768), keep the ones of the right length that come after the last combination returned, and return the smallest. Comparing the strings directly gives dictionary order, so this is correct.

The cost is the problem: every call scans all subsets, so one call costs O(2^n · n) time. At the limits, a test with thousands of calls does far too much work.

## Build the whole list up front

There are at most C(15, 7) = 6,435 combinations, so store all of them in dictionary order when the object is created.

Start with the first k positions. Store the combination they make. Then find the rightmost position that can still move one place right, move it, and reset every position after it to sit just after the one before. Stop when no position can move. This visits every combination exactly once, in order.

Take `mnop` with length 3. The positions start at (0, 1, 2) and give `mno`. Position 2 can move, giving `mnp`. Position 2 is now at its limit, so position 1 moves to 2 and position 2 resets to 3, giving `mop`. Then position 1 is at its limit, so position 0 moves to 1 and the rest reset, giving `nop`. No position can move, so the list is mno, mnp, mop, nop.

next returns the entry at the current position and moves on. has_next checks whether that position is still inside the list.

Time is O(C(n, k) · k) to build and O(1) per call. Space is O(C(n, k) · k).
