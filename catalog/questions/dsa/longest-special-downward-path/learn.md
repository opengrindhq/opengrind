## Pattern

A sliding window over the path from the root, with every change undone on the way back up (backtracking).

## Key insight

For each node, one number decides its longest special path: how high the path may start. Two limits set it. Going down, neither limit moves back up. Leaving a node puts both back.

## Questions that lead there

1. Show `question`. Why is the path from 1 to 4 special when the path from 0 to 4 isn't?
2. Pick a node as the bottom of the path. How many ways are there to go up from it?
3. Show `walk-up`, then step through it. Why can the walk stop at the first broken rule?
4. What does this cost when the tree is one long line of different values?
5. Nodes 3 and 4 have the same parent. How much of their way up is the same?
6. For one node, why is the highest allowed start always the best one?
7. Show `two-limits` with only the first way down. Which copy of 30 stops the path from starting higher? Show the triple limit.
8. Show the second way down. One value may be there twice. So which of the two orange nodes is the limit? Show the pair limit.
9. If we go one node further down, can either limit move up?
10. What must happen when the walk leaves a branch? Show `one-walk`, then step through it. Stop at node 4.

## Traps

- **Stopping at the first repeated value.** Ask: "How many values may be there twice?" Let them run `one-repeat-allowed`.
- **Using the deepest doubled value as the limit.** That forbids even one double. The second deepest is the limit. Let them run `one-edge-equal`.
- **Watching only the doubles.** A value there three times counts as one repeated value, so the pair limit can miss it. Let them run `triple-blocks`.
- **Not undoing a branch.** Ask: "Is node 3 above node 4?" Let them run `two-branches`.
- **Forgetting the tie.** Ask which of two paths of the same length wins. Let them run `two-branches`.
- **Measuring from the root, not from the start.** Let them run `triple-blocks`.
- **Recursing down a tree 50,000 nodes deep.** It can overflow the call stack. Let them run `deep-chain-repeats`.

## Prerequisites

- Depth-first search on a tree given as a list of edges.
- A sliding window over a list, such as the longest stretch with no repeated value.
- A sorted set, or a sorted list with binary search.
