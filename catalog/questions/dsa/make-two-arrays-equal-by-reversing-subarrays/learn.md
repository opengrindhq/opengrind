## Pattern

Ask what a set of allowed moves can reach, then check the one thing those moves can't change.

## Key insight

A reversal of two neighbours is a swap. Swaps of neighbours can rearrange the items into any order. So the order doesn't matter, only how many times each value appears.

## Questions that lead there

1. Take `[2, 1]`. Can one reversal turn it into `[1, 2]`?
2. Take `[3, 1, 2]`. Which moves could you make, and can you reach `[1, 2, 3]`?
3. What does a reversal of two neighbours do to the order?
4. If every order is reachable, what stays fixed no matter how you move things?
5. How would you check that two arrays have that property the same?

## Traps

- **Counts.** Ask: "Do the two arrays hold the same values, and the same number of each?" Let them run `count-trap`.
- **One move is enough.** Ask: "What if the answer needs two reversals?" Let them run `needs-two-moves`.
- **Only checking for equal arrays.** Ask: "If arr isn't already equal to target, what can the moves still do?" Let them run `pair-swapped`.

## Prerequisites

- Arrays and reading them in order.
- Counting how often each value appears.
