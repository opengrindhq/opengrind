## Pattern

Undo one step of a running total. Each element comes from two neighbouring prefixes.

## Key insight

XOR cancels a value it meets twice. Two neighbouring prefixes share every earlier element, so they differ only by the newest one. Combining them removes the shared part.

## Questions that lead there

1. If `pref[i]` and `pref[i - 1]` both include `arr[0]` through `arr[i - 1]`, what do they have in common?
2. Which operation on two numbers removes the shared part?
3. What does a value leave when it is combined with itself?
4. What should the first element be, since it has no earlier prefix?

## Traps

- **Wrapping the first element.** Ask what the earlier prefix of position 0 is. Let them run `wrap-trap`.
- **Subtracting instead of XOR.** Ask whether subtraction really removes the earlier part. Let them run `two-elements`.

## Prerequisites

- Bitwise XOR and its basic rules.
- Running totals, and how to undo one step of them.
