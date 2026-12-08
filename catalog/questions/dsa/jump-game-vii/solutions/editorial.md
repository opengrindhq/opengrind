## Check each range

Position `i` is reachable when it holds a zero and some reachable position lies between `i - max_jump` and `i - min_jump`. For each `i`, check every earlier position in that range. The answer is correct. Each position scans up to `max_jump - min_jump + 1` earlier positions, so the time is O(n * (max_jump - min_jump)) and the space is O(n) for the reachable flags. The scan stops at the first reachable start it finds, so the cost depends on the string.

## Slide the range

Keep a count of the reachable positions inside the range. When the current position moves on by one, the position `i - min_jump` joins the range, if it exists and is reachable, and the position `i - max_jump - 1` leaves it. Position `i` is then reachable when the count is above zero and it holds a zero. Each position joins and leaves once, so the time is O(n) and the space is O(n).

Walk through `010010` with jumps of 2 and 3. Positions 0, 2, 3 and 5 are reachable. Positions 2 and 3 come from 0, and position 5 comes from 2 or 3. Position 1 and position 4 hold ones, so they are never reachable. Position 5 holds a zero, and its range is positions 2 and 3, both reachable, so the count is above zero and the answer is true.
