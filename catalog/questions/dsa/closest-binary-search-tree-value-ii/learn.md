## Pattern

Turn a structure into a sorted list, then answer a nearness question by searching for the best run of neighbours.

## Key insight

Once the values are sorted, the k nearest values to a target are always k values in a row. The best run can be found by comparing its two outer ends with the target, which lets a binary search skip half the candidates each step.

## Questions that lead there

1. What order does an in-order walk give a binary search tree?
2. In a sorted list, which values are closest to a target?
3. If you slide a window of length k one step, which two values change?
4. When the window's first value is farther than the value just after it, which way should the search move?

## Traps

- **Only the search path.** Ask which values the path to the target never touches. Let them run `path-only-trap`.
- **Only values above the target.** Ask what happens when the target is close to a value just below it. Let them run `one-side-trap`.

## Prerequisites

- Binary search trees and in-order traversal.
- Binary search on a sorted array.
