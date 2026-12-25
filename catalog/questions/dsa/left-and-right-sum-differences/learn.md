## Pattern

Prefix sum in one variable: a single pass that keeps the sum of everything before the current position.

## Key insight

The left sum, the number at the position and the right sum always add up to the total of the whole list. So once you know the total and the left sum, subtracting gives the right sum. Nothing is added up again.

## Questions that lead there

1. Show `question`. Pick a position. Which numbers go into each sum, and which number is in neither?
2. What is the left sum at position 0? What is the right sum at the last position?
3. How would you answer every position with no cleverness? About how many additions is that for 1,000 numbers?
4. Move one position along. Which numbers change sides?
5. So how do you keep the left sum up to date as you move?
6. You know the total of the whole list and the left sum. What is the right sum? Show `one-pass`, then step through it.
7. Look at the grid. What do the grey cells save you?
8. Should the number at the position join the left sum before you work out the right sum, or after?
9. At position 0 of the example, what is the left sum minus the right sum? Is that what the question asks for? Show `sign-left-on`, then step through it.

## Traps

- **Leaving the minus sign on.** Ask: "Can two sums be a negative distance apart?" Let them run `two-elements`.
- **Adding the number to the left sum too early.** Ask: "Which side does this number belong to?" Let them run `large-center-element`: position 0 gives 99, not 101.
- **Leaving the number inside the right sum.** Ask what is still in the total once the left sum is taken away. Let them run `two-elements`: position 0 gives 13, not 9.
- **Treating a list with one number as special.** Ask what is on each side of it. Let them run `single-element`: both sums are 0, so the same code works.

## Prerequisites

- Arrays and a single pass over them.
- Keeping a sum while you walk through a list.
- Absolute value.
