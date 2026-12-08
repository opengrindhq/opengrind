## Pattern

A sorted array has a boundary around any value. Find that boundary once, and both answers sit next to it.

## Key insight

The floor and the ceiling are neighbours in the sorted order, around `x`. If you find the first value that is at least `x`, the ceiling is that value and the floor is the one before it. The exception is when the ceiling equals `x`: then the floor is `x` as well.

## Questions that lead there

1. If you inserted `x` into the array, where would it go?
2. Which two values would be on either side of it?
3. What changes when `x` is already in the array?
4. Do you need to read every element to find that spot?
5. What is the first position where a value is at least `x`? How can you find it quickly in sorted data?
6. What happens when that position is the very first or the very last one?

## Traps

- **Strictly greater for the ceiling.** Ask what the ceiling of a value that is in the array should be. Let them run `exact-middle`.
- **Stopping one element early.** Ask whether the last element can ever be the ceiling. Let them run `value-limits-top`.
- **Forgetting the exact match for the floor.** With every value equal to x, is there a value before the boundary? Let them run `all-equal-exact`.

## Prerequisites

- Arrays and index arithmetic.
- Searching a sorted array by halving the range.
