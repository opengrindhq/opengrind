## Pattern

Depth-first search with a stack of starting points: walk one whole line, and note the starts of other lines on the way.

## Key insight

Every diagonal below the root starts at a left child, and that child's parent lies on a diagonal. So walking a diagonal passes the tops of others. Each node but the root is a left child, added once as a top, or a right child, reached once by a step right.

## Questions that lead there

1. Show `question`. Which nodes start a diagonal, and where does each one end?
2. Take the diagonal from the root. Does it count? How do you know?
3. You are handed one node on its own. Can you tell if it starts a diagonal?
4. Show `search-tops`, then step through it. What does it cost to learn that a node starts a diagonal?
5. How many looks could that be for 100,000 nodes?
6. Every top except the root is somebody's left child. Where is that parent?
7. So what could you write down while you go down a diagonal? Show `walk-down`, then step through it.
8. Stop at the step where the 2 doesn't match the 7. This diagonal can't count now. Why do we still look at that node's left child?
9. How many times is each node visited, and why?

## Traps

- **Leaving a diagonal at the first value that differs.** Its later left children are lost. Ask: "Who starts at the node you didn't look at?" Let them run `example-4`, or `heap-fifteen`.
- **Checking only the top two nodes.** Ask: "Can it break further down?" Let them run `prefix-trap`.
- **Counting every equal pair of parent and right child.** A line of three equal nodes is one diagonal, not two. Let them run `right-chain-short`.
- **Going down from every node.** That counts the lower part of a diagonal as well. Let them run `example-3`.
- **Counting a single node.** Let them run `one-node`.
- **Going down only from the root.** Let them run `mixed-branches`.

## Prerequisites

- Binary trees: left child, right child, and a missing child.
- A stack: the last one in is the first one out.
