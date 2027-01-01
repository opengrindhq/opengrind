## Pattern

Entry and exit times from one depth-first walk. Each subtree becomes a span of numbers, so a question about the tree becomes two comparisons.

## Key insight

Between entering x and leaving it, the walk enters only nodes below x. So y is below x, or is x, exactly when its entry number falls inside the span of x.

## Questions that lead there

1. Show `question`. Pick the pair (1, 5). How can you tell that 1 is not above 5?
2. Each node knows only its parent. So which is easier, looking down from x or up from y? Show `climb`, then step through it.
3. What is the longest such a climb can be? What does that cost for 100,000 pairs?
4. The second and third pairs both climb from node 5. What could we work out once, before any pair?
5. Walk the tree and finish one branch before starting the next. Number the nodes as you enter them. Show `spans`, then step through the first few steps.
6. We entered node 2 and have not left it yet. Which nodes can get a number now?
7. So what do the numbers of a node and everything below it look like together? Finish `spans`.
8. You have the span of x and the number of y. How do you answer the pair? Show `ask`, then step through it.
9. Would the number of x and the number of y be enough, without the end of the span? Show `start-only`, then step through it.

## Traps

- **Comparing only entry times.** Ask: "Node 2 was entered before node 1. Is it above node 1?" Let them run `sibling-trap`.
- **Letting the end of the span count as inside.** The exit time is the first number not in the span. With `<=` there, `sibling-trap` says node 2 is above node 1.
- **Moving up before checking.** A climb that starts at the parent of y never finds a node to be its own ancestor. Let them run `lone-root`.
- **A recursive walk.** Ask how deep the calls go when the tree is one long chain. `chain-tree` has 100,000 nodes in one line.

## Prerequisites

- A tree given as a list of parents, and how to turn it into lists of children.
- Depth-first search, and a stack that replaces recursion.
