## Pattern

Find what the allowed moves can never change, then put each part that can move in its best order.

## Key insight

A swap never changes the counts from left to right, so no number leaves its run. Inside a run any order can be reached. So sort each run where it stands, and check that the whole array is ascending.

## Questions that lead there

1. Show `question`. Which neighbours in this array may swap?
2. How would you try it with no cleverness at all? Show `scan`, then step through it. Why does the 1 stay behind the 13?
3. When can you stop scanning? Show `rescan`, then step through it. How far left does the 1 move in one scan?
4. Look at the counts from left to right before and after a swap. What changed?
5. So how far can a number ever travel? What stops it?
6. Inside a stretch where every count is the same, which orders can swaps reach?
7. Which of those orders do you want? Show `runs`, then step through it.
8. The 9 has the same count as the 6 and the 5. Why is it not in their run?
9. If the result still falls somewhere, could other swaps have fixed it?
10. What if we gathered equal counts from the whole array? Show `jump`, then step through it. Which number was jumped?

## Traps

- **Counting binary digits, not set bits.** Ask: "How many set bits has 3? And 2?" Let them run `trap-bit-length`.
- **Gathering equal counts from the whole array.** Ask: "What would the 2 have to pass to reach the front?" Let them run `trap-global-groups`.
- **Stopping after one scan.** Ask: "Where is the smallest number after one scan?" Let them run `trap-single-pass`.
- **Forgetting the last run.** A loop that writes a run only when the count changes never writes the last one. Let them run `pair-blocked` and `last-run-unsorted`.

## Prerequisites

- Binary form, and counting the set bits of a number.
- Sorting a list, and checking that a list is ascending.
