## Pattern

Lowest common ancestor: write down every node's parent, then climb from both nodes to where they meet.

## Key insight

The shortest walk goes up from the start to the lowest node above both, then down to the destination. Once every parent is written down, both climbs are easy.

## Questions that lead there

1. Show `question`. The start is 2 and the destination is 7. Which moves would you make?
2. From a node, which moves can the code make by following a link? Which one can't it make?
3. How could you find a node's parent with only links that go down? Show `search-again`, then step through it.
4. You now have the path from the root to each node. What does it mean if both begin with the same move? Show `drop-shared`, then step through it.
5. Look at `search-again` once more. Which nodes were read in every search? What could you write down to read them only once?
6. Show `parents`, then step through it. Why do we keep the side as well as the parent?
7. Climb from the start and mark every node. Now climb from the destination. Where should you stop, and why there? Show `two-climbs`, then step through it.
8. You noted the sides while climbing. In which order does the walk need them?
9. What does the walk look like if the start is above the destination? And the other way round?

## Traps

- **Always climbing to the root.** Ask: "Two nodes share a parent. How long is the walk between them?" Let them run `siblings-under-one-parent`.
- **Writing the sides in the order they were noted.** Ask: "Which move did you note first, and when does the walk make it?" Let them run `two-letter-descent`.
- **Leaving the start out of the marked nodes.** Ask what happens when the destination is below the start. Let them run `left-then-right`.
- **Comparing values to pick a side.** The tree isn't sorted. Let them run `unordered-values`.

## Prerequisites

- Visiting every node of a binary tree with a loop.
- Maps and sets.
