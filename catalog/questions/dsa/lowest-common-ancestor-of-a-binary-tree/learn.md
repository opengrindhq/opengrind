## Pattern

Record every node's parent in one walk, then follow two paths up the tree to the first node they share.

## Key insight

Every node has exactly one path up to the root, and that path holds all of its ancestors. Mark the path from `p`, with `p` itself. The first marked node on the way up from `q`, starting with `q` itself, is the lowest node above both.

## Questions that lead there

1. Show `question`. Which nodes have both p and q beneath them? Which of those is the lowest?
2. How would you answer with no cleverness at all? What does each search read again?
3. Standing on p, how would you list its ancestors? What stops you?
4. What could you write down, visiting each node once, so that you can go up from anywhere? Show `record-parents`, then step through it.
5. Why does the root get no record?
6. How many ways up are there from one node? What does the way up from p hold?
7. Show `two-climbs` and step through the climb from p. The blue nodes are p's ancestors: what must the answer's colour be?
8. Now climb from q. Why is the first blue node the answer, and not a higher one?
9. Can the climb from q ever reach the top without meeting a blue node?
10. What if p is above q? Show `one-above`, then step through it. What would go wrong if p were not marked?
11. What does each part cost, in time and in space?

## Traps

- **Forgetting that a node counts as its own ancestor.** Ask: "If p is above q, which node is the answer?" Let them run `ancestor-trap`.
- **Taking what the left side finds.** Ask: "If the left side finds one node, where could the other be?" Let them run `left-first-trap`.
- **Using the order of the values.** Ask: "Does this tree keep smaller values on the left?" Let them run `not-a-search-tree`.
- **Recursing on a very deep tree.** Ask how deep the calls go when the tree is one long chain and both targets are at the bottom.

## Prerequisites

- Visiting every node of a binary tree with a stack.
- Using a node as a key in a hash map or a set, compared by which node it is and not by its value.
