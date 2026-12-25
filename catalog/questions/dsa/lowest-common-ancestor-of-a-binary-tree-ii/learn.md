## Pattern

Record every node's parent in one full walk, check that both values were seen, then follow two paths up to the first node they share.

## Key insight

Every node has exactly one path up to the root, and that path holds all of its ancestors. Collect the path from `p`, with `p` itself. The first collected node on the way up from `q`, starting with `q` itself, is the deepest node with both beneath it. A value is missing only if a walk of every node never met it, so check that before climbing.

## Questions that lead there

1. Show `question`. Which nodes have both p and q in their subtree? Which of those is the deepest?
2. How would you answer with no cleverness at all? What does each search read again?
3. Standing on p, how would you list the nodes above it? What stops you?
4. What could you write down in one walk, so that you can go up from anywhere? Show `record-parents`, then step through it.
5. Now a value may be missing. After how many nodes can you be sure of that? Show `absent-value`, then step through it.
6. What if the search stops at the first of p and q that it meets? Show `fooled-search`, then step through it. Which nodes did it never look at?
7. How many ways up are there from one node? What does the way up from p hold?
8. Show `two-climbs` and step through the climb from p. What colour must the answer be?
9. Now climb from q. Why is the first blue node the answer, and not a higher one?
10. What if p is above q? Show `one-above`, then step through it. What would go wrong if p were not collected?
11. What does each part cost, in time and in space?

## Traps

- **Returning the one value that was found.** Ask: "The search came back with p. Did it ever see q?" Let them run `q-missing-trap`.
- **Climbing before checking.** Ask: "If p is not in the tree, what does the climb from q ever meet?" Let them run `missing-p`.
- **Leaving p out of its own path.** Ask: "If p is above q, which node is the answer?" Let them run `ancestor-trap`.
- **Starting the second climb one node too high.** Ask: "If q is above p, where should the climb stop?" Let them run `skewed-left`.

## Prerequisites

- Visiting every node of a binary tree with a stack.
- Looking up a value in a hash map or a set.
