## Pattern

Count the ways to finish from a shrinking corner of the grid, one cut at a time.

## Key insight

Every cut leaves a smaller corner behind, and the ways to finish from it depend only on where it starts and how many pieces are still to make. Remember those counts instead of working them out again.

## Questions that lead there

1. Write the cuts out as a sequence. How many sequences are there for a 50 by 50 grid?
2. After one cut, what shape is the rest of the pizza?
3. What do you need to know about that shape to count its ways?
4. How many different shapes can you reach that way?
5. Which of them do you meet more than once?
6. How do you check quickly that a cut-off strip holds an apple?

## Traps

- **Forgetting the last piece.** Ask: "Does the piece that goes to the last person need an apple?" Let them run `trap-empty-tail`.
- **Forgetting the modulus.** Ask: "What does the statement ask you to return when the count is huge?" Let them run `large-all-apples`.

## Prerequisites

- Two-dimensional arrays, and counting with prefix sums.
- Dynamic programming over a small number of states.
