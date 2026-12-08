## Pattern

Compute one number per subtree, bottom up, and then score each possible cut with it.

## Key insight

Cutting an edge gives two numbers that add up to the whole. So once the whole total is known, each cut needs only the piece below it. All those pieces can be collected in a single pass, because a node's piece is its own value plus its children's pieces.

## Questions that lead there

1. Cutting one edge makes two pieces. How are their totals related to the total of the whole tree?
2. For one edge, which piece is easy to name, and how would you get its total?
3. If you walked each piece from scratch, how much work would that be for the whole tree?
4. What is a node's piece built from? Which pieces must be ready before it?
5. In what order do you visit the nodes so that children come out before their parent?
6. When should the modulus be applied, and why?

## Traps

- **Only the root's edges.** Ask: "Must the best cut touch the root?" Let them run `deep-cut-wins`.
- **Reducing early.** Ask: "Does taking the remainder keep the order of the products?" Let them run `mod-trap`.
- **Products that overflow.** Ask: "How big can a piece total be, and what is the biggest product of two of them?" Let them run `overflow-small`, whose best product already passes 2^31 with only eleven nodes.

## Prerequisites

- Binary trees and the level-order way of writing them.
- Breadth-first traversal, and why parents come before children in it.
- Modular arithmetic, and that a remainder can change the order of numbers.
