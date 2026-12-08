## Pattern

Halving recursion: each round splits the string in two, and the right half is a changed copy of the smaller string. You go down one round at a time instead of building anything.

## Key insight

The right half is the left half read backwards with every bit changed. So a position in the right half has the same bit as its mirror position in the left half, except changed. You never need the full string. You walk down through smaller strings and count how many changes you have passed.

## Questions that lead there

1. How long is Tn? How many bits would you have to write to build it?
2. Where is the single middle bit, and what is its value?
3. If k is in the right half, which position in the smaller string matches it?
4. Does the right half match the left half in order, or backwards?
5. Each time you take a step like that, what happens to the bit's value?
6. What do you do when k is exactly the middle?

## Traps

- **Forgetting the change.** Ask: "Is this bit the same as its mirror image?" Let them run `second-half-first`.
- **Reading the copy in order.** Ask whether the right half is a copy in the same order as the left. Let them run `mirror-check`.

## Prerequisites

- Binary digits and changing a bit.
- Recursion, or a loop that goes down one level at a time.
- Keeping a simple flag that flips each time you take a step.
