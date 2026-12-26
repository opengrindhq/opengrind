## Pattern

When something flips at every step, look for a number that flips with it. Then read that number instead of taking the steps.

## Key insight

Every move to a neighbouring square flips the colour. The same move changes the column number or the row number by one, so their sum flips between even and odd. The two start together at a1, black and even, and never fall out of step.

## Questions that lead there

1. Show `question`. a1 is black. How could you find the colour of e4 with no cleverness at all?
2. What colour is b1, and what colour is a2? How do you know?
3. If you walk from a1 to e4 one square at a time, what do you have to keep track of?
4. Show `walk-from-a1` at its start. Why might the number in each square help?
5. Step through `walk-from-a1`. Before each step, ask for the next colour and the next sum.
6. Does it matter whether a move goes across or up?
7. What do all the white squares' sums have in common? Could any square break that?
8. So which part of the walk do you still need? Show `rule-on-e4`, then step through it.
9. How do you turn the letter e into the number 5?
10. Would the row number be enough on its own? Show `row-alone`, then step through it.
11. Suppose you call a square white when its column is odd and its row is even. Show `half-the-white` at its start. Which white squares would you miss? Then step through it.

## Traps

- **Judging a square by its row alone.** Ask: "What do the squares of row 1 look like from left to right?" Let them run `e1-edge`.
- **Checking only one kind of white square.** Ask: "Is every white square on an odd column?" Let them run `b1-edge`.
- **Counting the columns from 0.** Ask: "What sum does a1 get now, and what colour is that?" Let them run `example-2`.

## Prerequisites

- Taking one character of a string, and turning a letter or a digit character into a number.
- Odd and even numbers, and the remainder after dividing by 2.
