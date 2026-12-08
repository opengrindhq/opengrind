## Pattern

Many range updates, then one read of every position. Record each update at its ends and carry a running total across the string.

## Key insight

A range shift only changes the total at its two ends. A running total carried across the string applies it to every letter in between. The order of the shifts does not matter, since only the total step at each position counts.

## Questions that lead there

1. Pick one position. Which shifts cover it?
2. Write the brute force out loud. How many steps is it when every shift covers the whole string?
3. If you walk left to right, when does a shift start to affect the letters, and when does it stop?
4. What single number could you change at those two points instead of changing every letter?
5. Once the totals are known, how do you turn a total into a letter, including a negative total?

## Traps

- **Ignoring the direction.** Ask what a back shift does to the letters it covers. Let them run `cancel-out`.
- **Wrapping only once.** Ask how far one letter can move when many shifts cover it. Let them run `piled-shifts`.

## Prerequisites

- Arrays and a single left-to-right pass.
- Reading a letter as a number with its character code, and taking a value modulo 26.
