## Pattern

Work out the best value of every size of piece, from small to large. Each cut leaves two smaller sizes that are already known. This is dynamic programming over rectangle sizes.

## Key insight

What a piece can earn depends only on its height and width, not on how it was cut out. So each size is worked out once: its own price, or the best two smaller sizes that one cut leaves, whichever is more.

## Questions that lead there

1. Show `question`. How could you cut this wood so that both shapes sell? How much is that?
2. Take any one piece. What are your choices for it?
3. Suppose you cut it in two. Does what you do with one part change what the other can earn?
4. So how much does one cut bring? Show `every-cut`, then step through it.
5. Look at the 2 × 1 piece in that picture. It has a price, so why do we cut it?
6. What do the orange boxes tell you? How many different sizes are there?
7. What must you know about a piece to say what it is worth? Does it matter where it was cut from?
8. Now take wood 1 wide. In which order would you work out the heights? Show `one-wide`, then step through it.
9. Why can we stop at the middle of a piece?
10. Now allow cuts down as well. Which cells does a piece need? Show `every-size`, then step through it.
11. At 2 × 3, one choice sells every bit of the wood and the other wastes a strip. Which one wins, and why?

## Traps

- **Turning a piece to use another price.** Ask whether 2 tall and 1 wide is the same shape as 1 tall and 2 wide. Let them run `grain-trap`.
- **Adding the prices of the two parts, not their best values.** That allows only one cut. Ask what a part with no price could still earn. Let them run `example-3`.
- **Cutting in one direction only.** Ask how the 2 × 2 square would ever come out of the wood. Let them run `example-1`.
- **Stopping just before the middle.** Ask which cut gives two equal halves. Let them run `tall-strip`.
- **Losing the price of the whole piece.** Ask what a piece earns when no cut helps. Let them run `whole-sheet`.
- **A total that is too big for 32 bits.** Ask what 40,000 unit squares at the top price add up to. Let them run `full-board-cells`.

## Prerequisites

- Two-dimensional arrays and nested loops.
- A function that calls itself, and where it stops.
- Keeping the largest of several totals.
