## Pattern

Post-order totals: finish every child before its parent, then score each possible cut with the total below it.

## Key insight

A node's piece is its own value plus its children's pieces, so one pass from the leaves up gives the piece for every cut. The other side of a cut is the whole total minus that piece.

## Questions that lead there

1. Show `question`. Cut the edge above the 2. Which nodes come away, and what does each side add up to?
2. If you know the sum of the whole tree, how many sums does each cut still need?
3. What is the simplest way to try every cut? Show `each-cut`, then step through it.
4. Which nodes were read more than once? How many reads is that on a line of 50,000 nodes?
5. Suppose the pieces of a node's two children are known. How do you get the node's own piece?
6. In what order must the nodes be finished? How can a list written level by level give you that order?
7. Show `add-up`, then step through it. Why is the total of the 1 finished when its turn comes?
8. Now each cut takes one subtraction and one product. Show `score-cuts`, then step through it. Why is the root left out?
9. Two products are compared after taking remainders. Can the wrong one win? Show `remainder-too-soon`, then step through it.
10. How large can a product get, and which number type holds it?

## Traps

- **Only the root's edges.** Ask: "Must the best cut touch the root?" Let them run `deep-cut-wins`.
- **Taking the remainder too soon.** Ask: "Does a remainder keep the order of the products?" Let them run `mod-trap`.
- **A 32-bit product.** Ask how large two sums can get when multiplied. Let them run `overflow-small`: eleven nodes already pass 2^31.
- **Adding a node into its parent too early.** Going forwards through the list hands up a total that is not finished. Let them run `skewed-chain`.

## Prerequisites

- Binary trees, and listing one level by level.
- Modular arithmetic: what a remainder is, and that it can change which number is larger.
- The largest value a 32-bit and a 64-bit integer can hold.
