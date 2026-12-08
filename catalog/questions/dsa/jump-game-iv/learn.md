## Pattern

The fewest moves through a graph where every move costs the same. The graph here is implicit: each index links to its neighbours and to every index with the same value.

## Key insight

Every move costs one jump, so the first time a search reaches an index is the cheapest. Expanding a value group once is enough, since later members of the same group can only give the same or a later distance.

## Questions that lead there

1. If each index is a place and each move is a road, what does a route from index 0 look like?
2. If every road costs the same, which place do you reach first, and what does that say about its distance?
3. Two indices with the same value are linked. If you have already used that link from one of them, what would using it again from another one give you?
4. How do you find all indices with a given value without scanning the whole array each time?
5. Which moves can take you backwards, and why might you need them?

## Traps

- **Taking the farthest equal value.** Ask whether a nearer index could lead to a shorter route. Let them run `greedy-trap`.
- **Dropping the step back.** Ask whether the left neighbour is ever useful. Let them run `step-back-trap`.
- **Forgetting that the start can be the end.** Ask what happens when the array has one element. Let them run `single-cell`.

## Prerequisites

- Breadth-first search and its queue.
- Grouping items in a hash map by a key.
