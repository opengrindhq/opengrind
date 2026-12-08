## Pattern

Some brackets are fixed and some are free. Read left to right, and keep the possible states of the string as a range, not as a single answer.

## Key insight

A free bracket can open or close, so the number of open brackets is a range of values. Only the two ends of that range decide the answer: the high end catches a string that goes negative, and the low end must reach zero at the end.

## Questions that lead there

1. Which brackets are fixed, and what do the fixed ones alone force?
2. For a free bracket, how many open brackets could be waiting at that point?
3. Can the open count ever be forced below zero? What happens to the lowest count then?
4. Why would one number for the open count not be enough?
5. Is there a quick check on the length that rules out some strings at once?
6. At the end of the string, which count must you have?

## Traps

- **Counting instead of ordering.** Ask whether the position of a locked bracket matters. Let them run `order-trap`.
- **One balance only.** Ask whether a free bracket can close as well as open. Let them run `free-pair`.
- **Odd length.** Ask what a single bracket can ever pair with. Let them run `lone-bracket`.

## Prerequisites

- Reading a string with an index and checking brackets as you go.
- Keeping a running count, and what it means for it to go negative.
