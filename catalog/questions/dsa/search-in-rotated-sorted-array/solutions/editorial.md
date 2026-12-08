## Scan the list

Look at each value in turn and return the index of the first one that matches. This is correct for any rotation, and at 5,000 values it runs fast enough to pass every test. The statement asks for O(log n) time, though, and a scan takes time proportional to the length. So it answers the question without meeting its requirement. Time is O(n) and space is O(1).

## Find the ordered side, then keep the side that holds the target

Take the middle. If the middle is the target, you are done. Otherwise one side of the middle is still in increasing order. You can tell which: if the left end is at most the middle, the left side is ordered; otherwise the right side is. Test whether the target lies inside the ordered side's range, using its two ends. If it does, the target can only be in that side, so keep that side. If not, it must be in the other side. Each step halves the list, so the time is O(log n). The space is O(1).

Walk through `[11, 14, 2, 5, 8]` looking for 5. The middle, index 2, holds 2. The left end 11 is bigger than 2, so the right side is ordered: 2, 5, 8. The target 5 lies between 2 and 8, so keep the right side, now indices 3 to 4 since index 2 was already checked. The new middle, index 3, holds 5. The answer is index 3.
