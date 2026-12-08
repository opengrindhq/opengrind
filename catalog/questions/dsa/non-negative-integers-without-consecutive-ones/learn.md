## Pattern

Count values in a range by walking their digits, and at each place where the bound has a 1, count the choices that drop below the bound.

## Key insight

The number of valid bit patterns of a given length does not depend on what came before, so it can be computed once for each length. Walking the bits of n then adds the right count at each 1, and stops at the first clash.

## Questions that lead there

1. How many numbers are there from 0 to a billion?
2. Where n has a 1, what can the bits below it be if the number is to stay below n?
3. How many valid patterns are there of length 1, of length 2, and of length 3?
4. How does the count of length k relate to the counts before it?
5. When n shows two 1s side by side, what can the walk still add?

## Traps

- **Stopping before n.** Ask whether n itself qualifies. Let them run `single-bit`.
- **Continuing past a clash.** Ask whether a number can still qualify once n has two 1s in a row. Let them run `three`.

## Prerequisites

- Binary notation and the bit shifts that test it.
- Counting strings with a rule about neighbours, by a recurrence.
