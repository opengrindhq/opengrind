## Pattern

Binary search on a rotated sorted list: compare the middle with the last value in range, with one extra, slower step for a tie.

## Key insight

A middle above the last value in range is before the drop, so the smallest value is after it. A middle below the last value has nothing smaller after it. When the two are equal, the smallest could be on either side. But the middle keeps a copy of the last value, so the last cell alone can go.

## Questions that lead there

1. Show `question`. The list was sorted, then some of its first values moved to the back. What does it look like if you draw each value at its height?
2. How would you find the smallest with no cleverness at all? Show `scan`, then step through it. What does that never use?
3. Show `last-value` up to the drop. How many times can the list step down, and where is the smallest value compared with that spot?
4. Now show the line at the last value. If a value is above it, which side of the drop is it on?
5. So if the middle is bigger than the last value, which cells can go? If it is smaller, can the middle itself be the smallest?
6. Show `tie` up to the two lists. When the middle equals the last value, which side holds the smallest?
7. Which single cell can you drop without risk, and why? Show the last stage.
8. Show `shrink`, then step through it. What does the tie cost, and what does the next look gain?
9. How many looks does a list of 5,000 equal values take?

## Traps

- **Treating a tie as the left side.** Ask: "If the middle equals the last value, can the drop still be to its right?" Let them run `hidden-min-among-equals`, then show tie-trap and step through it.
- **Returning the first value.** Ask: "Where does the smallest value sit after the rotation?" Let them run `two-drop`.
- **Claiming O(log n) for every list.** Ask what each look rules out in `all-equal`.

## Prerequisites

- Binary search on a sorted list, keeping the two ends right as the range shrinks.
- What moving the start of a sorted list to the back does to its order.
