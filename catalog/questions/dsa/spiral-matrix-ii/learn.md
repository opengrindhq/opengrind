## Pattern

Walk a spiral by shrinking the unfilled part one side at a time.

## Key insight

Each side of the spiral is one full edge of what is still empty. Once the side is filled, it is gone, so the empty part is one row or column smaller on that side. Four limits describe the empty part at every step.

## Questions that lead there

1. Where do the numbers 1 and 2 go?
2. When does the walk have to turn?
3. After the top row is filled, what is the new top left of the empty part?
4. Which cell does each side share with the next one, and who should fill it?
5. How do you know when to stop?
6. For an odd side, where does the last number end up?

## Traps

- **Stopping the rings too early.** Ask: "For an odd side, is any cell left after the last full ring?" Let them run `odd-centre-trap`.
- **Writing the corner twice.** Ask: "Which side should own each corner?" Let them run `smallest-pair`.

## Prerequisites

- Two dimensional lists and index arithmetic.
- Following how a loop's limits change, and what happens when they cross.
