## Pattern

Build sequences one step at a time, where a step is allowed only if a condition on the grid holds, and count the sequences that finish.

## Key insight

Two patterns that use the same dots and end on the same dot have the same ways to continue. So the search can remember the set of used dots and the current dot, and reuse that count instead of walking the same branches again.

## Questions that lead there

1. Which moves between two dots are blocked, and by what?
2. Which pairs of dots have a dot exactly in the middle of the line between them?
3. If two patterns use the same dots and end on the same dot, do they have the same next moves?
4. How many different sets of used dots are there on a 3 by 3 grid?
5. How would you add up the counts for every length from m to n?

## Traps

- **Missing the middle dot.** Ask what sits between dot 1 and dot 3. Let them run `three-with-jumps`.
- **Only some lines checked.** Ask whether a diagonal passes through the centre. Let them run `one-to-four-diagonal`.
- **Empty range.** Ask what the answer is when m is bigger than n. Let them run `range-empty`.

## Prerequisites

- Depth-first search over choices, and backtracking.
- Storing a set of small integers as the bits of one number.
