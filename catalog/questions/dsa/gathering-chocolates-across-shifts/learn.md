## Pattern

A running minimum for each kind, carried from one shift to the next, while trying every number of shifts.

## Key insight

One more shift gives each kind exactly one new price. The lowest price kept so far stands for all the older ones, so one comparison per kind is enough.

## Questions that lead there

1. Show `question`. What moves when we shift, the price or the kind?
2. With no shifts at all, what do we pay?
3. Suppose we stop after exactly two shifts. Which prices could kind 3 have been bought at?
4. Does it matter to the shift cost which of those moments we buy at?
5. So what is the total for a fixed number of shifts? Show `reread`, then step through it.
6. Why is there no point in making as many shifts as there are chocolates?
7. Look at the grey rows from one step to the next. Which of them is new?
8. What is the one number worth remembering from all the older rows, for each kind? Show `carry`, then step through it.
9. The total falls and then climbs. What does each extra shift save, and what does it cost?

## Traps

- **Checking only the first price and the newest one.** Ask: "Was there a better moment in between?" Let them run `trap-middle-cheap`.
- **Using only the prices after the last shift.** Then shifting never saves anything. Ask when we are allowed to buy, and let them run `example-1`.
- **Leaving out the total for no shifts.** Ask what happens when a shift costs a fortune. Let them run `costly-shift`.
- **Buying only the cheapest chocolate, once for every kind.** That always pays for the most shifts. Let them run `example-3`.
- **Adding up in a 32-bit integer.** In Java and C++ the sum overflows. Let them run `max-size-all-max`.

## Prerequisites

- Arrays and nested loops.
- Wrapping round the end of an array with the remainder, `%`.
- Keeping the smallest value seen while reading a list once.
