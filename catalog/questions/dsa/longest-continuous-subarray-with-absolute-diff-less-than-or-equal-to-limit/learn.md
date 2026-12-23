## Pattern

A sliding window, with two monotonic deques that keep its largest and smallest numbers ready.

## Key insight

Adding a number never narrows a run, so the left end only moves right. And once a later number is at least as big, an earlier one is never needed as the largest again, because it leaves the run first. The smallest works the same way.

## Questions that lead there

1. Show `question`. Which two numbers in a run decide whether it fits?
2. How would you find the longest run with no cleverness? Show `every-start`, then step through it.
3. A run just broke the limit. Why is there no point stretching it further?
4. Now fix the right end and take in one more number. Could a start that was already too wide fit again?
5. So which way can the left end move? Show `window`, then step through it.
6. The largest number just dropped out at the left. How do you find the new largest without searching the run?
7. A bigger number arrives after a smaller one. Can the smaller one ever be the largest again?
8. What does that leave waiting, and in what order? Show `fronts`, then step through it.
9. When the 2 arrives, why does dropping the 6 not help?
10. One arrival can cause many removals. Why is the total still linear?

## Traps

- **Checking neighbours only.** Ask whether small steps always mean a narrow run. Let them run `steady-climb`.
- **Checking the two ends only.** Ask whether a number in the middle can be the smallest. Let them run `ends-trap`.
- **Storing values and dropping equal ones.** Ask what happens when the older of two equal numbers leaves the run. Trace `[1, 1, 2, 2]` with a limit of 0 by hand: the answer is 2.

## Prerequisites

- Arrays and positions.
- Keeping a running largest and smallest.
- A deque: adding and removing at both ends.
