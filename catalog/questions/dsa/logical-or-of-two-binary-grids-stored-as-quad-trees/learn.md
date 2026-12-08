## Pattern

Two trees that split a square into quarters. Work on the quarters in pairs, and stop early when one side already decides the answer.

## Key insight

A leaf of 1 settles its whole square, so the other tree doesn't need to be looked at there. A leaf of 0 settles nothing. It only means the other tree's quarters are the answer. Once the quarters are combined, a square of one value must be a single leaf.

## Questions that lead there

1. Before any code, how big is the grid? How many cells would you need to write out?
2. If one square is a single leaf of 1, what can you say about the same square in the other tree?
3. If one square is a leaf of 0, what is the OR of that square with the other tree?
4. After combining four quarters, when must the result become one leaf instead of four?
5. Why is each node visited only once?

## Traps

- **Leaf of 1 loses to a split.** Ask what a leaf of 1 does to the same square of the other grid. Let them run `ones-leaf-beats-split`.
- **Forgetting to merge.** Ask what four leaves of 1 under one node should become. Let them run `collapse-to-one`.
- **Merging by the wrong test.** Ask when four results may become one leaf, and whether the two inputs have to be equal for that. Let them run `two-by-two-cross`.
- **Handing over a leaf of 0's partner untouched.** Ask whether the other tree is always in smallest form. Let them run `nested-redundant`.

## Prerequisites

- Recursive functions over a tree of four children.
- Telling when a region is uniform.
