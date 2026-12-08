## Pattern

Solving a problem on every contiguous stretch of a string, from short stretches to long ones, where a stretch depends on smaller stretches inside it.

## Key insight

A turn can cover a letter that was already printed, so the cost of a stretch depends on which later place shares a turn with its first letter. Whatever sits between the two shared places is a smaller stretch with its own answer. Filling a table of answers for every stretch keeps each one from being worked out twice.

## Questions that lead there

1. If each turn printed one letter, what would the answer be for the whole string?
2. When can one turn cover two places? What must be true of their letters?
3. If a turn covers the first letter and a later place, what is left between them?
4. What is left after the later place?
5. Which stretch do you need answers for before you can answer the whole string?
6. Which order lets every smaller answer be ready when you need it?

## Traps

- **Counting blocks of equal letters.** A later block can share a turn with an earlier one. Let them run `sandwich`.
- **Sharing a turn only at the ends.** A shared turn can reach a matching letter in the middle. Let them run `nested-block`.
- **Recursing without remembering answers.** It is correct, but the same stretches come back again and again. Ask how many distinct stretches there are, and let them time it on `max-two-letters`.

## Prerequisites

- Two-dimensional tables, filled in an order that makes each entry's inputs ready first.
- Splitting a problem on a range of positions, and reading the smaller ranges it leaves.
- Recursion, and why saving answers in a table avoids repeated work.
