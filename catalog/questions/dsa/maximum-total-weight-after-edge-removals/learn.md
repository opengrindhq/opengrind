## Pattern

Dynamic programming on a tree, from the leaves up: each node hands its parent two totals, one for each state of the edge between them.

## Key insight

The edge above a node affects the part below it in one way only: it takes a slot or it doesn't. So every child edge comes down to one gain, and a node keeps the largest positive gains that fit.

## Questions that lead there

1. Show `question`. Which node touches too many edges? Which edge would you remove there?
2. What is the first quick rule you would try? Show `heaviest-first`, then step through it. What did the heaviest edge block?
3. Hang the tree from node 0. Look at node 1: what can the rest of the tree change about the part below it?
4. If the edge above node 1 is removed, how many slots are left for its child edges? And if it is kept? Show `two-cases`, one side at a time.
5. So how many totals must each node hand to its parent?
6. For one child edge, how much more do we get by keeping it than by removing it?
7. A node has more child edges than slots. Which ones should it keep? When should it leave a slot empty?
8. Which nodes must be finished before node 1 can choose? Show `list-nodes`, then step through it. From which end should we read the list?
9. Show `leaves-up`, then step through it. Before each step on an edge, ask for the gain. Before each step on a node, ask for both totals.
10. Why is the answer the top node's total for a removed edge?

## Traps

- **Keeping the heaviest edges first.** Ask what the middle edge blocks. Let them run `path-trap`.
- **Forgetting that the edge above takes a slot.** Ask: "How many edges does this node touch now?" Let them run `example-2`.
- **Filling every slot.** A gain can be negative even though every weight is positive. Let them run `example-1`.
- **Taking the nodes in number order, from the last to the first.** A parent can have a larger number than its child. Let them run `random-tree-small-a`.
- **Sorting the child edges by weight.** Ask: "Which edge below the child is lost if we keep this one?" The gain counts that loss; the weight doesn't. Let them run `heavy-edge-small-gain`.
- **Adding in 32 bits.** In C++ and Java the total can pass two billion. Let them run `big-star-large`.
- **Walking the tree with recursion.** Ask how deep the calls go when the tree is one path of 100,000 nodes.

## Prerequisites

- Turning a list of edges into a list of neighbours for each node.
- Walking a tree with a stack.
- Sorting, and why the few largest numbers give the largest sum.
