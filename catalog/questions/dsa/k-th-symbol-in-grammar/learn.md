## Pattern

A table built from its previous row, where each item is found by tracing it back to one item in an earlier row.

## Key insight

Every item in a row is a copy of one item above it, or the opposite of that item. So a position can be traced back one row at a time, and each step halves it. Count the opposites along the way.

## Questions that lead there

1. Which position in the row above does position 5 come from?
2. Which half of a pair is the copy, the first or the second?
3. What does the walk do to the position, and how many steps does it take?
4. What does a flip do to the answer, and in what row does the walk stop?
5. Why does the row number matter, when the position alone looks like the whole story?

## Traps

- **Using the position alone.** Ask: "Does the row number change the answer?" Let them run `parity-trap`.
- **Flipping the wrong half.** Ask which half of a pair is the copy. Let them run `odd-flip-trap`.

## Prerequisites

- Recursion, or a loop that reduces a problem one step at a time.
- Integer division and parity.
