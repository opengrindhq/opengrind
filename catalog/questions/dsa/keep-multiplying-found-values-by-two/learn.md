## Pattern

Repeat a step while a lookup succeeds, and return the value where the lookup first fails.

## Key insight

The next value is always forced: it is double the current one. So the only question at each step is whether that one value is in the list. A set answers it in one lookup, and where the value sits never matters.

## Questions that lead there

1. Show `question`. Which value do you look for first? Is it there?
2. You found it and doubled it. Which value do you look for next, and when do you stop?
3. How would you do this with no cleverness at all? Show `scan-each`, then step through it.
4. In the search for 2, how many items were read? Were any of them read before?
5. How many times can a value double if only values up to 1,000 can be found?
6. Could you read the list just once, and double at every match? Show `one-pass`, then step through it. Where was the 4 when it was needed?
7. Does a search use the position it finds, or only whether the value is there?
8. What could you keep, so that one lookup answers that? Show `set-check`, then step through it.
9. The list has 6 twice. Why does the set need it only once?
10. Why can't the chain skip a missing value and go on from a larger one?

## Traps

- **Doubling once.** Ask: "After the first doubling, what do you look for next?" Let them run `doubled-twice`.
- **One pass in list order.** Ask: "Could the value you need be earlier in the list than the one you just matched?" Let them run `chain-in-the-middle`.
- **Jumping over a gap.** Ask: "If 2 is in the list but 4 is not, do 8 and 16 matter?" Let them run `gap-in-chain`.
- **A yes/no array that is too short.** For those who mark each value in an array with 1,001 places. Ask: "What is the largest value you will check?" Let them run `top-value`.

## Prerequisites

- Loops that run while a condition holds.
- Sets: adding a value, and asking whether a value is in one.
