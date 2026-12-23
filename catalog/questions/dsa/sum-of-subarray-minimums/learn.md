## Pattern

Adding up a value over every range where it is the smallest, by counting how far it reaches on each side with a monotonic stack.

## Key insight

A value stays the smallest until the piece grows into a smaller one, on either side. Any start it can use goes with any end it can use. So the pieces it owns number `left × right`, and one product adds them all. Equal values stop the reach on one side only, so a tied piece has one owner.

## Questions that lead there

1. Show `question`. How many pieces does this array have, and what is the smallest value of each?
2. How would you add them up with no cleverness at all? Show `every-piece`, then step through it.
3. How many pieces is that for 30,000 values?
4. Look at the finished grid. What shape do the cells holding 5 make, and why?
5. For one value, what stops a piece from growing further left while that value stays the smallest?
6. A new value arrives that is no larger than an earlier one. Can the earlier one still be the nearest smaller value for anything later? Show `left-reach`, then step through it.
7. If two equal values sit in one piece, which one should own it? What must change on the right side? Show `right-reach`, then step through it.
8. You know a value's starts and its ends. How many pieces is that, and what do they add? Show `owned-blocks`, then step through it.
9. How do you know no cell is missed or tinted twice?

## Traps

- **Counting only one side.** Ask: "A value can be the smallest of pieces that run far to its right. Where are those pieces counted?" Let them run `rising-run`.
- **Counting ties twice.** Both sides run past an equal value. Ask who owns a piece with two equal smallest values. Let them run `equal-pair`.
- **Dropping ties.** Both sides stop at an equal value, so nobody owns that piece. Let them run `equal-pair` again.
- **Adding the two counts instead of multiplying.** Ask how many ends go with each start. Let them run `example-4`.

## Prerequisites

- A stack, and why each item is pushed and popped at most once.
- Working modulo a number, and when a sum needs 64 bits.
- Why an O(n²) scan is too slow at 30,000 values.
