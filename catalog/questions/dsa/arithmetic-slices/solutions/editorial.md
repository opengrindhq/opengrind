## Check every subarray

Take every start and every end at least two places later. Check that all the gaps between neighbouring values in that subarray are equal. Count the subarrays that pass.

This is correct. It is cubic in the worst case: for 5,000 values it checks on the order of billions of gap comparisons. The time is O(n³), and the space is O(1).

## Extend from each start while the gap holds

Fix a start. Its first gap is the difference of its first two values. Extend the end one value at a time, and each time the new gap matches, the subarray from the start to the new end is arithmetic, so count it. Stop when the gap breaks.

This is correct, and it is quadratic: O(n²) time with O(1) space.

## Keep a running count of parts ending here

Look at each value from the third one on. Let `run` be the number of arithmetic parts that end at this value and have a length of at least three, where all the gaps match.

If the gap just before this value equals the gap before the one before it, the run extends. Every part that ended at the previous value is still arithmetic, and the new value adds one more part for each of them, plus the new three-value part. So `run` grows by one. Add `run` to the total. If the gap changes, no part ends here, so `run` goes back to zero.

Walk through `6, 9, 12, 13, 14, 15`. The gaps are 3, 3, 1, 1, 1. At the value 12, the gaps 3 and 3 match, so `run = 1` and the total is 1, for the part `[6, 9, 12]`. At 13, the gap changes to 1, so `run = 0`. At 14, the gaps 1 and 1 match, so `run = 1` and the total is 2. At 15, `run = 2` and the total is 4. The two new parts ending at 15 are `[13, 14, 15]` and `[12, 13, 14, 15]`. The answer is 4.

The time is O(n), since each value is looked at once, and the space is O(1).
