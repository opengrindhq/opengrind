## Pattern

Minimum swaps to sort: treat each level as a permutation, and count its cycles.

## Key insight

Draw an arrow from each position to the place where the value it needs sits. The arrows form separate loops. One swap adds at most one loop, and a sorted level has one loop for each position. So a level needs its size minus its number of loops.

## Questions that lead there

1. Show `question`. Which nodes can ever trade values? What does that split the problem into?
2. How would you sort one level by hand, one swap at a time? Show `swap-home`, then step through it.
3. What is slow in that? Did we need to move the values at all to know the count?
4. For each position, where does the value it needs sit now? Show `loops` with only the level, then the arrows.
5. How many arrows go into one position? So can two paths ever join, and where must every path end? Now show the loops.
6. How many loops does a sorted level of four have? Show `one-swap` before any swap.
7. What happens to a loop when you swap two of its positions? And two positions from different loops? Show each in turn.
8. So what is the fewest swaps for a loop of three? For a loop of any length? Show `count-loops`, then step through it.
9. Why must a position be marked once it has been walked?

## Traps

- **Counting out-of-order pairs.** Ask: "The bottom level is 3, 2, 1, 7. How many pairs are out of order, and how many swaps do you need?" Let them run `inversions-trap`.
- **Counting wrong positions and halving.** Ask how many values the first swap puts home when three values are in a loop. Let them run `three-cycle-trap`.
- **Forgetting the marks.** Ask what the count becomes when a loop of two is walked from both of its positions. Let them run `two-small-cycles`.

## Prerequisites

- Reading a binary tree level by level.
- Sorting positions by the values they hold.
- Following positions from one to the next until you are back at the start.
