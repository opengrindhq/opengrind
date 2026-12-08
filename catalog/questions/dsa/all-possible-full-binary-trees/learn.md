## Pattern

Divide and conquer on a tree: a root plus two smaller copies of the same problem, with answers reused for the sizes that repeat.

## Key insight

A full tree is a root with two full subtrees, and each subtree has an odd number of nodes. The same smaller sizes come up over and over, so each one only needs building once.

## Questions that lead there

1. Which numbers of nodes can a full tree have? Why?
2. Once the root is placed, what is left over, and how is it shared?
3. Must the two sides be the same size?
4. For a size m, which sizes can the left side take?
5. While building size n, how often does the same smaller size come up?
6. What could you keep so that no size is built twice?

## Traps

- **Only the balanced split.** Ask: "Must both sides be the same size?" Let them run `seven-nodes`.
- **Even sizes.** Ask what a full tree with four nodes would look like. Let them run `four-nodes`.

## Prerequisites

- Recursion that builds a structure from smaller copies of itself.
- Why an answer for a smaller input can be stored and reused.
