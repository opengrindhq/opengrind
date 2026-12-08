## Pattern

Two paths that run up to the same root and merge: find where they merge, like two linked lists that join at a shared tail.

## Key insight

The answer is the first node the two upward paths share. If both walks are made the same length before they reach the shared part, two pointers moving in step land on it together. Either lift the deeper node until the depths match, or let each pointer walk its own path and then the other's: both walk depth of p plus depth of q steps.

## Questions that lead there

1. With no root, what can you do from `p` alone? Write out the nodes you pass on the way up from `p` and from `q` in Example 1.
2. Where do those two lists start to agree, and what is that node?
3. How would you find it if you were allowed extra memory?
4. Move both nodes up one step at a time. When do they meet, and when do they miss each other?
5. What would have to be true about their distances from the shared part for them to meet?
6. Can you make the two walks equally long without counting anything first?

## Traps

- **Trusting the node numbers.** The candidate climbs whichever node has the larger number, as if parents were numbered lower. Ask: "Is the root always node 0 here?" Let them run `parent-numbered-higher`.
- **Climbing in step from uneven depths.** Both pointers move up together from the start, so the shallower one passes the answer first and they only meet at the root. Ask: "Which of them reaches the shared node first?" Let them run `depth-gap`.
- **Leaving p out of its own path.** The set starts at p's parent, so when p sits above q it is never found. Ask: "Can p itself be the answer?" Let them run `p-is-parent`.
- **Climbing with recursion.** A depth helper that calls itself goes as deep as the tree. Ask: "How tall can a tree of a hundred thousand nodes be?" Let them run `long-chain`.

## Prerequisites

- Representing a tree by a parent array, and walking up it with a loop.
- A set for membership checks.
- The two-list merge idea from linked lists helps but isn't needed.
