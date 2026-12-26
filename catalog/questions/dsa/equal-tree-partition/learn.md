## Pattern

Work out a total for each node from its children's totals, then test every node's total against the whole tree.

## Key insight

Removing an edge cuts off one whole subtree. So if every subtree's total is known, each cut is one subtraction. A node's total is its own value plus its children's totals, so one pass with children first finds them all.

## Questions that lead there

1. Show `question`. Pick any line and remove it. Which nodes leave together?
2. How many different cuts does this tree have? Which node has no line above it?
3. How would you test every cut with no cleverness at all? Show `try-cuts`, then step through it.
4. If you know the whole tree's sum and the sum below the cut, how do you get the rest?
5. Look at the "nodes read" column. Which nodes were read more than once?
6. In a chain of 10,000 nodes with no good cut, how many reads is that, roughly?
7. Take a node with two children. If you already had both children's totals, what would be left to add?
8. So which nodes have to be done first? Show `totals`, then step through it.
9. With every total written down, what does one cut cost? Show `read-cuts`, then step through it.
10. What if the whole tree sums to zero? Show `no-cut`, then step through it.

## Traps

- **Trusting an even sum.** Ask: "Does an even sum promise a cut?" Let them run `parity-trap`.
- **Only cutting next to the root.** Ask whether a cut further down could be the only one. Let them run `deep-cut-trap`.
- **Testing the root as well.** Ask: "Which line would you remove for the root?" Let them run `zero-total-trap`.
- **Recursing down a very deep tree.** Ask how many calls would be open at once in a chain of 10,000 nodes. The code can use a list instead.

## Prerequisites

- Binary trees, and walking one with your own stack.
- Looking up a stored value in a hash map.
