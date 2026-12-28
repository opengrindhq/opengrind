## Pattern

Greedy packing: fill the best shape as far as it goes, then pay for what is left one spot at a time.

## Key insight

A staircase in a corner has the fewest open boxes, so it can hold the most on top. After the largest full pile, each new floor box along its edge brings in one more box than the one before.

## Questions that lead there

1. Show `question`. Why can the box on the left stand there, and the one on the right not?
2. Why is a corner a good place to start?
3. Show `which-shape` with the two shapes only. Both use six floor boxes. Which boxes have an open side? Show them, then show which boxes can hold another.
4. The layer on top needs a shape too. Which shape should it have? Step through `one-pile`.
5. How many boxes does each layer add to the one above it?
6. When should the pile stop growing? Show `grow-pile`, then step through it.
7. Some boxes are left over. Where on the floor would you put the first one, and can anything go on top because of it?
8. What does the second spot along the edge make possible? Show `edge-spots`, then step through it.
9. How many boxes can the third spot take? What if fewer are left?

## Traps

- **Forgetting the last few boxes.** Ask: "The next spot can't be filled. Where do these boxes stand?" Let them run `trap-six`.
- **Giving every left-over box its own floor spot.** Ask what the second spot along the edge blocks. Let them run `example-2`.
- **Building one layer too many.** The pile must not need more boxes than there are. Let them run `example-1`.
- **Counting layers and not floor boxes.** The bottom layer is a whole staircase. Let them run `full-pile-of-twenty`.

## Prerequisites

- Loops with a running total.
- Adding 1 + 2 + 3 and so on up to a number.
- Saying why a greedy choice is safe, at least informally.
