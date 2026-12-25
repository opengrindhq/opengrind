## Pattern

Dynamic programming over what is left: count the ways to finish from each corner of the grid, for each number of pieces.

## Key insight

Every cut leaves a smaller corner of the pizza. The ways to finish depend only on which corner it is and how many pieces are still to make, so each pair is counted once and kept.

## Questions that lead there

1. Show `question`. Which first cuts are possible here, and what must be true of the strip a cut takes off?
2. How would you count the ways with no cleverness at all? Show `every-cut`, then step through it.
3. Why is one strip crossed out, and what happens to everything after that cut?
4. After any number of cuts, where is the piece that is left? What is the least you need to know to name it?
5. Look at the two orange boxes at the end. What is the same about them, and what does that let you do?
6. How many different questions can there be on a 50 by 50 pizza with k = 10?
7. When one piece is left to make, how many ways are there? Show `last-piece`, then step through it. How do four boxes give the apples in a corner?
8. For two pieces, which boxes does a horizontal cut lead to? Which does a vertical cut lead to? Show `corners`, then step through it.
9. Why is the grid for one piece fewer always ready in time?

## Traps

- **Forgetting the last piece.** Ask: "Does the piece that goes to the last person need an apple?" Let them run `trap-empty-tail`.
- **Forgetting the strip that is cut off.** Ask: "Who gets the piece you just took off, and what is on it?" Let them run `example-4`.
- **Forgetting the modulus.** Ask: "What does the statement ask you to return when the count is huge?" Let them run `large-all-apples`.

## Prerequisites

- Two-dimensional arrays and nested loops.
- Prefix sums on a list. The two-dimensional kind is built in the lesson.
- Recursion, enough to read the tree of cuts.
