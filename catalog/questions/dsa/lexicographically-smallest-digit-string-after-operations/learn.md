## Pattern

Listing every reachable state. Search for the states first, then see that they have a simple form and list them directly.

## Key insight

Any chain of moves ends as one rotation, one amount added to the even positions, and one added to the odd positions. So we can loop over those choices instead of searching.

## Questions that lead there

1. Show `question`. Which digits does an add change, and which digits does a rotation move?
2. Can a move that makes the string larger still lead to the best answer? Try it on `4807`.
3. How would you find every string you can reach? Show `every-string`, then step through it.
4. Why does the list stop growing?
5. If you add and then rotate, which digits got the add? Could you have rotated first and had the same string later?
6. Add 4 to one digit again and again. Which totals come up? Show `cycles` up to the adds.
7. Rotate 6 digits by 4 again and again. Which rotations come up? Now show the rotations.
8. When can a digit at an even position ever change?
9. How many choices are there for the rotation, the even amount and the odd amount? Show `list-them`, then step through it.
10. Compare its strings with the list from `every-string`. What did we save?

## Traps

- **Never shifting the even positions.** Ask: "After one rotation by 1, where is the first digit?" Let them run `shift-after-rotate`.
- **Shifting the even positions when `b` is even.** Ask which positions a digit can visit when it moves two places at a time. Let them run `example-2`, which expects `1032`.
- **Trying every rotation.** Ask which rotations come up when 4 digits rotate by 2. Let them run `mixed-typical`, where a full list of rotations finds a string nobody can reach.
- **Only taking moves that shrink the string.** Let them run `example-1`. It stops at `0041`, but the answer is `0016`.

## Prerequisites

- Cutting and joining strings, and the remainder operator.
- Breadth-first search with a set of seen nodes.
- The greatest common divisor of two numbers.
