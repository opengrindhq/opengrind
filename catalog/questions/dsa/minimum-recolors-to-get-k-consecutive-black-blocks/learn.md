## Pattern

Every stretch of a fixed length is a candidate. Compare them all, cheaply.

## Key insight

Neighbouring stretches share almost all their blocks. Moving along by one block changes the count by at most one, so the count can be carried forward rather than rebuilt.

## Questions that lead there

1. How many stretches of length k are there in a row of n blocks?
2. How many white blocks does the first stretch hold?
3. When the stretch moves one block right, which block joins it and which one leaves?
4. Does either of those blocks change the white count, and by how much?
5. So what does each step cost you, if you update rather than recount?

## Traps

- **Missing the last stretch.** Ask: "Which start positions does your loop reach? Is the final one included?" Let them run `window-at-end`.
- **Never taking a block away.** Ask: "When a white block leaves the stretch, what happens to your count?" Let them run `stale-count-trap`.
- **Checking only the first stretch.** Ask: "Could the best stretch be somewhere in the middle?" Let them run `middle-run`.

## Prerequisites

- Strings and indexing.
- Counting matching characters in a range.
