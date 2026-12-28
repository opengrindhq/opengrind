## Pattern

Count what each edge adds, not what each pair weighs. The two sides of an edge come from subtree sizes, found bottom-up inside each group of type 1 edges.

## Key insight

A path uses an edge exactly when its two ends are on different sides of it. So a type 1 edge adds its weight once for every pair made of one vertex from each side of its group.

## Questions that lead there

1. Show `question`. Which edges decide whether a pair is good? What does its path weigh?
2. How would you find the total with no cleverness at all? Show `every-start`, then step through it.
3. Why does each walk add only the distances to larger numbers?
4. Which edge did those walks cross again and again? Could you handle it just once?
5. Show `one-edge` at its first stage. Which pairs have a path that uses this edge?
6. Now show its two sides. Why are the vertices across the dashed edge in neither side?
7. How many pairs is that, and what do they add together? Show the last stage.
8. To do this for every edge, what two numbers do you need? Show `walk-groups`, then step through it.
9. The order puts parents first. Which way should you read it so each size is complete in time?
10. Show `split-edges`, then step through it. Why does the first vertex of an order have no row?

## Traps

- **Counting the sides over the whole tree.** Ask: "Can a pair across a type 0 edge be good?" Let them run `type-0-breaks-chain`.
- **Walking from one vertex only.** Ask: "Does one walk reach every type 1 edge?" Let them run `two-islands`.
- **Adding sizes in the walk's own order.** Ask: "Is this size complete yet?" Let them run `descending-path`.
- **Counting each pair from both ends.** Ask: "Did you add this pair already?" Let them run `example-1`: the total comes out doubled.
- **Leaving out the remainder, or multiplying in 32 bits.** Ask how much one edge can add at the limits. Let them run `full-path-large`.

## Prerequisites

- Trees, parents and children, and a walk with a stack.
- Counting the vertices below each vertex, children before parents.
- Taking a remainder as a sum grows.
