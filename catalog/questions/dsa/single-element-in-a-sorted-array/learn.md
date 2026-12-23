## Pattern

Binary search for the place where a yes-or-no test changes its answer. Here the test is whether a pair starts at an even position.

## Key insight

Before the single value, every pair starts at an even position. The single value takes one cell, so every pair after it starts at an odd position. Compare an even position with the one after it. Equal means the single value is further on. Different means it is here or before.

## Questions that lead there

1. Show `question`. Which value has no partner, and how did you spot it?
2. How would you find it with no cleverness at all? Show `count`, then step through it. What does it read again and again?
3. The list is sorted. Where is a value's partner, if it has one? Show `scan`, then step through it.
4. When the walk stops, why is it the left value of the two that is alone, not the right one?
5. How many looks can that walk take? What does the question ask for instead?
6. Show `pair-starts` up to the blue cells. Before the single value, at which positions can a pair start, and why?
7. The single value takes one cell. What does that do to every pair after it? Now show the orange cells.
8. Compare each even position with the next one. How many times does the answer change along the list? Show the last row.
9. You look at an even position and the two are equal. What can you cross out? What if they differ?
10. The middle is odd. Where should you look instead? Show `halve`, then step through it.
11. When the two differ, why does `hi` stay on that position and not go one before it? Point at the second step.

## Traps

- **Comparing from an odd middle.** Ask: "Where is the partner of the value at an odd position, before the single value?" Let them run `middle-single`, then show parity-trap and step through it.
- **Starting the pairs at position 1.** Ask: "Where does the first pair start?" Let them run `end-single`.
- **Single value at the end.** Ask: "What is left if every pair matches?" Let them run `edge-values`.
- **Moving lo by one after a match.** Both cells of the pair are ruled out. Ask what the next middle would be on `edge-values` if lo moved to 1.

## Prerequisites

- Binary search on a sorted list, keeping the two ends right as the range shrinks.
- Even and odd positions, counted from 0.
