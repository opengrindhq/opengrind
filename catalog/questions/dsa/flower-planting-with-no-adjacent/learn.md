## Pattern

Label each node so that linked nodes differ, one node at a time, in a fixed order.

## Key insight

A garden with at most three neighbours can always find one of four types that none of them uses. So planting in order never gets stuck, and each choice made early stays valid.

## Questions that lead there

1. When you plant a garden, which gardens already have a type, and which of those touch it?
2. How many paths can one garden have, and how many types can those paths block?
3. If every garden has at most three neighbours, how many types do you always have free?
4. Does a garden need to know about gardens that come later in the order?
5. How do you record a path so that both of its gardens see it?
6. What should a garden with no paths get?

## Traps

- **Only three types.** Ask what happens when three neighbours use types 1, 2 and 3. Let them run `three-color-trap`.
- **One-way paths.** Ask whether garden 2 knows about garden 1 when it is planted. Let them run `one-path-pair`.

## Prerequisites

- Adjacency lists for a graph.
- Making a local choice that is safe because of a bound on what it must avoid.
- Counting how many values a small set can block.
