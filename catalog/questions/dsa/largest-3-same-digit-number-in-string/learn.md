## Pattern

A sliding window of fixed size: read every block of three once, and remember one value, the best so far.

## Key insight

Once a larger good block turns up, a smaller one can never be the answer. So `best` replaces a list of every good block. The blocks all have length three, so comparing them as text gives the same order as comparing them as numbers.

## Questions that lead there

1. Show `question`. Which good blocks can you see, and which is the largest?
2. How many starts does a string of `n` digits have for a block of three?
3. The plain way writes down every good block and picks the largest at the end. How long can that list get?
4. Show `scan` and step to the first good block. Could we return it now?
5. Step on until a larger good block turns up. Is there any reason to remember the smaller one?
6. At the last step of `scan`, how do you know no larger good block was missed?
7. How many good blocks does a run of four equal digits hold? Show `long-run` and step through it.
8. What does the code return when no block is good, and why does it need no special case?

## Traps

- **Counting only runs of exactly three.** Ask: "What is inside a run of four 4s?" Let them run `long-run-trap`, then show its picture.
- **Stopping at the first good block.** Ask whether a larger one could come later. Let them run `first-triple-trap`.
- **Turning the answer into a number.** Ask what happens to three zeros. Let them run `zero-run`.
- **Stopping one start too early.** Ask which start is the last one. Let them run `best-at-end`.

## Prerequisites

- Indexing into a string and slicing it.
- Comparing two strings of the same length.
