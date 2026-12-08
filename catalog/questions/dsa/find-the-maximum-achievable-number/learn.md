## Pattern

A counting rule read from the problem's moves, where each move does two things at once.

## Key insight

Each move changes the gap between the two numbers by two, not one, since both numbers move toward each other. So the largest start is the target plus twice the move budget.

## Questions that lead there

1. In one move, what happens to x? What happens to num?
2. By how much does the gap between x and num shrink in that one move?
3. If you have t moves, what is the widest gap you can close?
4. Does the answer depend on how the moves are split between x and num?
5. Can a move ever help by making the gap wider?

## Traps

- **Counting one per move.** Ask: "If x starts two above num, how many moves make them equal?" Let them run `one-move`.
- **Keeping the numbers inside the input range.** Ask: "Do the limits on the input also limit the numbers while they move?" Let them run `one-with-long-run`.

## Prerequisites

- Basic arithmetic on two numbers that change together.
- Reasoning about a quantity that shrinks by a fixed amount each step.
