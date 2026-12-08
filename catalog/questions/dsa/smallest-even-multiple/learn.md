## Pattern

Start from the smallest multiple of a number, and adjust it only when a condition fails.

## Key insight

The smallest multiple of n is n itself. It only has to change when it is odd, and then doubling it adds the missing factor of 2.

## Questions that lead there

1. What is the smallest positive multiple of n?
2. When does that multiple also divide by 2?
3. If it doesn't, what is the next multiple to try?
4. Why can't anything between n and 2n work?

## Traps

- **Always doubling.** Ask: "Is 4 already a multiple of 2?" Let them run `four`.
- **Returning n.** Ask: "Can an odd number be divided evenly by 2?" Let them run `seven`.

## Prerequisites

- What it means for one integer to be a multiple of another.
- The remainder operator.
