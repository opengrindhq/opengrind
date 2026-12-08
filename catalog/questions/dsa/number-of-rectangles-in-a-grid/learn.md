## Pattern

Counting shapes by their edges. A rectangle is fixed by a pair of horizontal edges and a pair of vertical edges, so the total is a product of two independent counts.

## Key insight

The top, bottom, left and right edges can be picked independently, and each full set of four picks gives one rectangle. So the answer is the number of horizontal pairs times the number of vertical pairs.

## Questions that lead there

1. How many rectangles does a single row of three cells hold? Count them by width.
2. Does a rectangle depend on where its top edge sits, or only on its height?
3. Which edges does a rectangle need to be fixed? Can you choose each one separately?
4. Once the two horizontal edges are chosen, how many vertical pairs are there?
5. So how many rectangles are there in total?

## Traps

- **Counting only squares.** Ask whether a strip one cell tall and two cells wide is a square. Let them run `tiny-strip`.
- **Dropping the outer edges.** Ask which edges bound the top row of a grid. Let them run `tall-strip`.
- **Overflow.** Ask how big the answer gets at the limits, and whether it fits in 32 bits. Let them run `thousand-square`.
- **Off-by-one in sizes.** Ask how many places a block one cell tall has in a column of seven cells. Let them run `seven-by-two`.

## Prerequisites

- Counting with products: if two choices are independent, the number of combined choices is the product.
- Choosing two items out of a set of n, and why that is n times (n - 1) divided by 2.
