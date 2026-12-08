## Pattern

Two sorted lists read together, one index into each, writing the smaller front as you go.

## Key insight

Both lists are in id order, so the smallest front id can never match anything later. That pair can be written out at once. When the two fronts share an id, the answer is their sum, and both lists move on.

## Questions that lead there

1. Which pair in the answer must have the smallest id? Where can you find it?
2. If the two fronts differ, can the smaller one still match a pair further along?
3. What should happen when the fronts match?
4. What is left over when one list runs out?

## Traps

- **Dropping the leftover tail.** Ask whether the other list is finished when one runs out. Let them run `first-only-tail`.
- **Dropping ids that appear once.** Ask whether an id from one list belongs in the answer. Let them run `disjoint-blocks`.
- **Moving one index on a match.** Ask which list still points at the id they just wrote. Let them run `one-id-shared`.

## Prerequisites

- Reading and writing pairs of values in arrays.
- Two indexes moving through sorted data.
