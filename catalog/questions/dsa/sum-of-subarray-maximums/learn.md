## Pattern

Adding up a value over every range where it is the largest, by counting how far it reaches on each side with a monotonic stack.

## Key insight

A value stays the largest until the piece grows into a larger one, on either side. Any start it can use goes with any end it can use. So the pieces it owns number `left × right`, and one product adds them all. Equal values stop the reach on one side only, so a tied piece has one owner.

## Questions that lead there

1. Show `question`. How many pieces does this array have, and what is the largest value of each?
2. How would you add them up with no cleverness at all? Show `every-piece`, then step through it.
3. How many pieces is that for 100,000 values?
4. Look at the finished grid. How many cells hold 4? Did we need to find it that many times?
5. For one value, what stops a piece from growing further left while that value stays the largest?
6. If two equal values sit in one piece, which one should own it? What must that mean for the reach to the left, and to the right?
7. A new value arrives that is larger than an earlier one. Can the earlier one still be the first to stop anything later? Show `left-reach`, then step through it.
8. What must change on the way back? Show `right-reach`, then step through it.
9. You know a value's starts and its ends. How many pieces is that, and what do they add? Show `owned-blocks`, then step through it.
10. What would go wrong if equal values never stopped each other? Show `tied-claims`, then step through it.

## Traps

- **Counting ties twice.** Both sides run past an equal value. Ask who owns a piece with two equal largest values. Let them run `pair-equal`.
- **Dropping ties.** Both sides stop at an equal value, so nobody owns that piece. Let them run `pair-equal` again.
- **Starting the largest value at zero.** Ask what the largest value of a piece of negative values is. Let them run `all-negative`.
- **Adding the two counts instead of multiplying.** Ask how many ends go with each start. Let them run `example-4`.
- **Keeping the sum in 32 bits.** Ask how large the total can get with 100,000 values of 10,000. Let them run `all-top-row`.

## Prerequisites

- A stack, and why each item is pushed and popped at most once.
- When a sum needs 64 bits.
- Why an O(n²) scan is too slow at 100,000 values.
