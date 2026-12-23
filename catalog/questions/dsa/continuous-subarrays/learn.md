## Pattern

A sliding window that counts every run ending at its right edge, with two monotonic deques that keep its largest and smallest values ready.

## Key insight

Leaving values out never widens a run. So when the window fits, every run that starts inside it and ends at its right edge counts too, and the window's length is how many. Adding values never narrows a run, so the left edge only moves right.

## Questions that lead there

1. Show `question`. Which two values in a run decide whether it counts?
2. How would you count the runs with no cleverness? Show `every-start`, then step through it.
3. A run just became too wide. Why is there no point stretching it further?
4. Now read the grid by column: fix where the run ends. If one start fits, what about the later starts?
5. So how many runs end at this value, without checking each one?
6. Take in one more value. Could a start that was already too wide fit again? Show `window`, then step through it.
7. The largest value just dropped out at the left. How do you find the new largest without searching the window?
8. A bigger value arrives after a smaller one. Can the smaller one ever be the largest again?
9. What does that leave waiting, and in what order? Show `fronts`, then step through it.
10. When the 5 arrives, why does dropping the 7 not help?
11. One arrival can cause several removals. Why is the total still linear?

## Traps

- **Checking only the first value.** Ask whether a new value only needs to be close to the first one in the window. Let them run `middle-gap-trap`.
- **Restarting at the new value.** Ask what happened to the shorter runs that still end here. Let them run `restart-trap`.
- **Moving the left edge only once.** Ask what is still in the window after one move, and step to the arrival of the 5 in the last picture. Let them run `example-4`.
- **A gap of exactly 2.** Ask whether "no more than 2" includes 2. Let them run `two-edge-gap`.
- **A total that overflows.** Ask how many runs 100,000 equal values have, and whether that fits in 32 bits.

## Prerequisites

- Arrays and positions.
- Keeping a running largest and smallest.
- A deque: adding and removing at both ends.
