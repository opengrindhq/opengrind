## Shift every letter in every range

Apply the shifts in order. For each shift, walk from `start` to `end`, move each letter one step forward or back, and wrap around the alphabet. This is correct, and it is the first thing to write.

It costs O(n · m) time, where n is the length of the string and m is the number of shifts. A shift can cover the whole string, and there can be 50,000 of them, so that is billions of steps at the limits. It is too slow there.

## Add each shift at its ends and sweep once

Shifts add up. Each letter's final position depends only on the total step it receives, and that total does not depend on the order of the shifts. So record the total, not the steps.

Keep an array `changes` one longer than the string. For a shift `[start, end, d]`, add `step` (1 for forward, -1 for back) at `changes[start]`, and take it away at `changes[end + 1]`. Sweep left to right with a running total `net`. At each position, `net` is the total step that letter receives. Add it to the letter and wrap modulo 26.

Take `s = "xyz"` with shifts `[0, 2, forward]` and `[1, 1, back]`. The first shift adds 1 at index 0 and takes 1 away at index 3. The second adds -1 at index 1 and takes it away, adding 1, at index 2. The totals are `changes = [1, -1, 1, -1]`. The running totals at the three positions are 1, 0 and 1. So x moves to y, y stays y, and z moves to a. The answer is `yya`.

This takes O(n + m) time and O(n) space, so it is fast at the limits.
