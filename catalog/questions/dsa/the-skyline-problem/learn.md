## Pattern

Move across the buildings from left to right, and keep only the tallest one still standing at each point.

## Key insight

The outline changes only at an edge. At each edge, you need the tallest building that is still standing. A structure that keeps the largest value on top lets you read that quickly, and an ended building can be dropped once it reaches the top.

## Questions that lead there

1. Where can the outline change? Can it change in the middle of a flat stretch?
2. At one edge, which buildings matter for the height there? How would you find the tallest one?
3. After a building ends, what should happen to the height? What if a shorter one still stands?
4. You need the largest of a set that keeps changing. Which structure gives you that cheaply?
5. When you pop an ended building, does it have to be the one you just added?
6. How do you avoid writing the same height twice in a row?

## Traps

- **Keeping ended buildings.** Ask what the height should be after the first block has ended. Let them run `gap-between`.
- **Forgetting the shorter block under a tall one.** Ask what takes over when the tall block ends while a shorter one still stands. Let them run `tall-ends-first`.
- **Writing a point at every edge.** Ask whether the outline changes at a point where two blocks of the same height meet. Let them run `touching-equal`.

## Prerequisites

- Sorting a list of events and walking through it in order.
- A priority queue or heap, and what it gives you in constant time at the top.
