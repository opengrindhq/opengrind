## Pattern

Count only what a move changes. Then split the moves into cases, and find each case's best from a smallest and a largest value.

## Key insight

Reversing a piece keeps every gap inside it, so only the gaps at its edges matter. Drawn as bars on the number line, two old gaps that stand apart are replaced by two that both cross the space between them. The best middle piece comes from the earliest end and the latest start.

## Questions that lead there

1. Show `question`. How do you work out the score of this list?
2. How would you find the best reversal with no cleverness at all? Show `every-piece`, then step through it.
3. How many pieces does a list of 30,000 numbers have, and what does each recount cost?
4. Show `two-edges`. Which gaps are the same after the reversal, and why?
5. If the piece starts at the first number, how many gaps change?
6. So how do you find the best piece that touches an end? Show `one-cut`, then step through it.
7. Now the piece is in the middle. Show `far-bars` up to the old gaps. Where will the new bars run?
8. Show the new gaps. How many times is the shaded space crossed?
9. What if the two old bars overlap? Show `overlap-bars`.
10. Which two bars would you like, out of all of them? What do you need to remember to find them? Show `widest-space`, then step through it.
11. How do you combine the best gain from an end with the best gain from the middle?

## Traps

- **Trying only pieces that touch an end.** Ask what happens to a piece with a neighbour on both sides. Let them run `middle-wins`: they get 26, not 35.
- **Trying only pieces in the middle.** Ask how many gaps change when the piece starts at the first number. Let them run `ends-win`: they get 26, not 30.
- **Adding the two gains together.** Ask how many reversals are allowed. Let them run `example-2`: they get 32, not 30.
- **Counting the space once.** Ask how many of the two new bars cross it. Let them run `example-4`: they get 16, not 20.
- **Starting the earliest end or the latest start at zero.** Ask whether any bar really ends at zero. Let them run `increasing-run`: they get 20, not 13.
- **Keeping the total in 32 bits.** Ask how large the total can get with 30,000 numbers. Let them run `alternating-extremes`, where the total passes 5 billion.

## Prerequisites

- Arrays and a single pass over them.
- Absolute difference as a distance on the number line.
- Keeping a running smallest and largest value.
