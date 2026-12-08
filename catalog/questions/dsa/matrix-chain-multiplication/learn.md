## Pattern

Solve every block of neighbouring matrices, shortest first. A bigger block is built from two smaller blocks and one join.

## Key insight

Any grouping of a block ends with one last multiplication. That join splits the block into a left part and a right part, and each part is best grouped on its own. So the cheapest cost for a block is the best split point, plus the cheapest costs of its two parts, plus the cost of the final join.

## Questions that lead there

1. For two matrices, how many groupings are there, and what does each cost?
2. For three matrices, which multiplication is last? What do its two sides look like?
3. Does the cheapest first join always lead to the cheapest total? Try a chain where it doesn't.
4. If you knew the cheapest cost for every shorter block, how would you price a longer one?
5. In which order must you fill the table so each side is ready before you need it?

## Traps

- **Multiply in the given order.** Ask: "Does the order you were given always cost the least?" Let them run `left-to-right-trap`.
- **Cheapest join first.** Ask: "What does the cheapest join do to the next join?" Let them run `cheapest-pair-trap`.
- **One matrix.** Ask: "What is the cost of a chain with nothing to join?" Let them run `example-2`.

## Prerequisites

- Two-dimensional arrays and nested loops.
- Seeing a problem as smaller blocks of itself.
- Why a local best choice can fail, at least informally.
