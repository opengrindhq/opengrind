## Pattern

Backtracking with pruning: cut one piece at a time from the left, and go no further once the running total is over the number.

## Key insight

Pieces are never negative, and an extra digit never makes a piece smaller. So once the running total is over the number, nothing later can bring it back, and every way that starts like that is skipped.

## Questions that lead there

1. Show `question`. Which numbers up to 9 pass, and what do you return?
2. Show `every-number`, then step through it. How many ways are there to cut a square of two digits?
3. How many ways are there for four digits? Show `every-way` at its start. How does one more digit change that?
4. Step through the rest of `every-way`. Which two shortcuts would have missed 36?
5. Look at the rows that begin with the same piece. What work is done again for each of them?
6. If you take one piece from the left, what question is left? Show `search-passes`, then step through it.
7. Why is the total 99 red? Why could the search stop at the green total?
8. Show `search-fails` and step to the total 37. Is that a match?
9. Step to the end. Why does 136 rule out two ways without adding either of them up?
10. How do you know that no way was missed?

## Traps

- **Adding up the digits.** Ask: "Does each piece have to be a single digit?" Let them run `ten-and-zero`.
- **Trying only two pieces.** Ask: "How many pieces may a square be cut into?" Let them run `three-pieces`.
- **Forgetting the whole square.** Ask: "Can you make no cut at all?" Let them run `one`.
- **Accepting the total with digits left.** Ask: "Has every digit been used?" Let them run `sixty`.
- **Stopping when the total equals the number.** Ask: "Could the pieces left all be 0?" Let them run `ten-and-zero`.
- **Adding a square once for each way.** Ask: "What if two ways both work?" Let them run `ninety-nine`.

## Prerequisites

- Recursion, and going back from a choice that failed to try the next one.
- Reading a run of digits as a number, by place value.
- Counting choices: every gap that is cut or left alone doubles the ways.
