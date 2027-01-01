## Pattern

Walk the tree depth first, and keep the values on the current path in a binary trie with counts. Answer each query when the walk is at its node.

## Key insight

Settle the XOR one binary digit at a time, from the biggest. A digit that differs is worth more than all the smaller digits together, so one walk down the trie finds the best partner. Counts let a node be taken out again when the walk leaves it.

## Questions that lead there

1. Show `question`. Which nodes may the tinted query use? Is the biggest of them always the best partner?
2. How would you answer one query with no cleverness? Show `climb`, then step through it.
3. Look down the column of node 0. What happens on a chain of 100,000 nodes with 30,000 queries?
4. Write the query value and the path nodes in binary. Which digit matters most to the XOR, and why?
5. At that digit, which nodes do you want? What about the nodes that miss it: can they catch up later? Show `digit-by-digit`, then step through it.
6. How many choices is that for one query, if values go up to 200,000? Does the length of the path matter?
7. Building that tree again for each query is as slow as the climb. When you step from a node to its child, how does the path change? And when you step back up?
8. So what must a box remember before a node can be taken out of it? Show `walk`, then step through it.
9. At the moment the query is asked, which nodes are counted?
10. What if we never took anything out? Show `left-behind`, then step through it.

## Traps

- **Never taking a node out.** Ask which branch the picked node is in. Let them run `sibling-branch`. If their walk visits the first child first, let them run `mixed-nine`.
- **Taking a node out, but walking into boxes at 0.** Ask what a count of 0 means for a query. Let them run `sibling-branch`. If their walk visits the first child first, let them run `mixed-nine`.
- **Asking before the node itself is added.** The path includes the query's own node. Let them run `two-nodes`.
- **Using 17 digits because node numbers fit in 17.** Query values go up to 200,000. Let them run `top-of-range`.
- **Picking the biggest node on the path.** Let them run `example-1`.
- **Walking with recursion.** Ask how deep the calls go on one long chain. Let them run `chain-large`.

## Prerequisites

- Binary digits and XOR.
- A trie, or prefix tree.
- Walking a tree depth first with your own stack.
