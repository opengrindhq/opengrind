## Pattern

Simulate a sequence of growing chunks, and count the chunks instead of the units.

## Key insight

The gift sizes grow by one each time, so the total given after many gifts grows with the square of the gift count. That makes the number of gifts small even for a huge pile. Hand out whole gifts, and cut the last one short.

## Questions that lead there

1. If you gave gifts of 1, then 2, then 3, how many candies would the first three gifts use?
2. Could a billion candies be given one at a time in a reasonable time? Why not?
3. How many gifts would a billion candies need, roughly?
4. When the row wraps round, does the gift size start again?
5. What should happen when the next gift is bigger than the candies left?

## Traps

- **Gifts restarting at each wrap.** Ask: "After the row wraps, how big is the next gift?" Let them run `fixed-gift-trap`.
- **Overshooting the last gift.** Ask what the total must come to at the end. Let them run `short-last-trap`.

## Prerequisites

- Integer arithmetic and loops.
- Modulo for wrapping around a row.
