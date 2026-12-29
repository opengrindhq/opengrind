## Pattern

When something flips at every step, look for a number that flips with it. Then read that number instead of taking the steps.

## Key insight

Every move to a neighboring square flips the color. The same move changes the column number or the row number by one, so their sum flips between even and odd. Two squares share a color exactly when their sums are both even or both odd.

## Questions that lead there

1. Show `question`. Which rule about colors does the statement give you?
2. You are standing on b2. How could you find out whether d4 matches, using only that rule?
3. Show `walk`, then step through it. Before each step, ask whether the next square is blue or orange.
4. What did the walk have to remember? Did it matter which squares it went through?
5. Now give the columns numbers too, from 1 for a. What changes in the two numbers when you move right? When you move up?
6. Show `sums-follow` at its start, then step through it. Before each step, ask for the next color and the next sum.
7. What do the sums of all the dark squares have in common? Could any square break that?
8. So which part of the walk do you still need? Show `compare`, then step through it.
9. Would it work to check the columns and the rows apart? Show `near-miss`, then step through it.
10. How do you turn the letter h into the number 8?

## Traps

- **Checking the columns and the rows apart.** Ask: "What happens to both numbers when you move one square diagonally?" Let them run `diagonal-up`.
- **Asking for equal sums.** Ask: "Do all dark squares have the same sum?" Let them run `example-1`.
- **Comparing only the columns.** Ask: "Do all squares in one column share a color?" Let them run `rook-move`.

## Prerequisites

- Taking one character of a string, and turning a letter or a digit character into a number.
- Even and odd numbers, and the remainder after dividing by 2.
