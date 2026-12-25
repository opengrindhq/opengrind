## Pattern

Work out a value for each node from its children's values, and count the values in a hash map.

## Key insight

A node's subtree sum is its own value plus its two children's subtree sums. With every child done before its parent, each node takes one short sum, and nothing below it is read again.

## Questions that lead there

1. Show `question`. How many subtrees does this tree have? What is the sum of each?
2. How would you find every sum with no cleverness at all? Show `each-subtree`, then step through it.
3. Look at the "nodes read" column. How often is a leaf read in total?
4. In a chain of 10,000 nodes, how many reads is that, roughly?
5. Take a node with two children. If you already had both children's sums, what would be left to add?
6. So which nodes have to be done first? Show `children-first`, then step through it.
7. How do you visit children before parents without recursion?
8. How do you keep track of how often each sum came up?
9. What do you return when several sums share the highest count? Show `tie`, then step through it.

## Traps

- **Returning one sum when several tie.** Ask: "If three sums each come up once, how many do you return?" Let them run `all-tied-trap`.
- **Leaving out the root.** Ask: "Is the whole tree a subtree too?" Let them run `root-counts-trap`.
- **Recursing down a very deep tree.** Ask how many calls would be open at once in a chain of 10,000 nodes. The code can use a list instead.

## Prerequisites

- Binary trees, and walking one with your own stack.
- Counting with a hash map.
