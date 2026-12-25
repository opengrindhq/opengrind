## Pattern

A pass from the root down a tree, where each node adds its own part to what its parent hands it.

## Key insight

Both walkers' times are fixed before Alice chooses: hers is the node's depth, and Bob has only one way up. So each gate has one fixed share for her, and her total at a node is her parent's total plus that share.

## Questions that lead there

1. Show `question`. How many seconds does Alice need to reach node 3? Does it matter which leaf she is heading for?
2. Which nodes does Bob ever visit? Does he have any choice?
3. Show `who-is-first`, then step through it. At node 4, who is first, and what does Alice get?
4. What happens at node 2, where both arrive in the same second?
5. What does Alice get at a node Bob never visits?
6. Now each gate has a known share. How would you find the best leaf with no cleverness at all? Show `leaf-by-leaf`, then step through it.
7. Which gates did we add more than once? What if 50,000 leaves hung along one long path?
8. If you know Alice's total at a node's parent, what is her total at the node?
9. In what order must you take the nodes for that to work? Show `hand-down`, then step through it.
10. Which of those totals can be the answer, and which can't?

## Traps

- **Ignoring Bob.** Ask: "Has Bob already opened any gate on Alice's path?" Let them run `bob-behind`.
- **Giving Alice a shared gate in full.** Ask: "What happens to a gate that both of them reach in the same second?" Let them run `tie-half`.
- **Timing Bob to every node.** Ask: "Would Bob ever walk that way?" Let them run `negative-tie`.
- **Walking to the best next gate.** Ask what lies behind it. Let them run `greedy-trap`.
- **Counting node 0 as a leaf.** Ask whether Alice may stop where she starts. Let them run `root-one-neighbour`.
- **Starting the best at zero.** Ask what happens when every leaf loses money. Let them run `example-2`.
- **Adding up every path in full.** Right, but too slow when many leaves are deep. Let them run `caterpillar-deep`.

## Prerequisites

- A tree as lists of neighbours, and finding each node's parent once a root is chosen.
- Breadth-first or depth-first search from the root.
