## Pattern

A window slides along the array and keeps a property that must hold for the whole window. When a new item breaks the property, the window shrinks from the left until it holds again.

## Key insight

Pleasant values use disjoint bits, so the bits of a whole window can be stored as one number. Removing a value from that number is the same as clearing its bits, which makes shrinking the window cheap.

## Questions that lead there

1. Two values in a window clash when they share a bit. How do you check a new value against the whole window quickly?
2. If the window's values use different bits, what happens to their bits when you combine them with OR?
3. Can you undo one value's contribution to that combined number? What operation does it?
4. When a new value clashes, which values must leave the window, and in what order?
5. Why does each value enter and leave the window only once?

## Traps

- **Restarting on a clash.** Ask which earlier values still fit once the new one arrives. Let them run `reset-trap`.
- **Checking only neighbours.** Ask whether two values with another value between them can clash. Let them run `neighbour-trap`.
- **Dropping the wrong value.** Ask which value should leave the window when a clash happens. Let them run `mixed-long`.

## Prerequisites

- Bitwise AND and OR.
- Sliding window with two indices.
- Why XOR can remove a value whose bits do not overlap with the others.
