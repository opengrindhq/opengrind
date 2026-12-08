## Pattern

Pick the extremes of a list: the biggest values go into one product, the smallest into the other.

## Key insight

The best difference always uses the two largest values in one product and the two smallest in the other. Those four values can be found in a single pass, since each one is only ever compared against the current extremes.

## Questions that lead there

1. Which two values should make the first product as big as possible?
2. Which two should make the second product as small as possible?
3. Does a value have to be next to another to be used in a pair?
4. If the largest value appears twice, can both copies go into the same pair?
5. What do you need to remember about the values you have already seen to answer this in one pass?

## Traps

- **Using the first two entries.** Ask: "Where does the smallest value sit in the list?" Let them run `front-pair-trap`.
- **Removing repeated values.** Ask whether two positions with the same value count as two choices. Let them run `repeated-maximum-trap`.
- **Starting the minimums at zero.** Ask what the smallest value is when the list has no zeros. Let them run `four-rising`.

## Prerequisites

- Keeping a running maximum and minimum while looping.
- Multiplying two integers and subtracting one product from another.
