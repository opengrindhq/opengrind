## Pattern

Read a flat list into a tree in one pass, then walk the tree level by level and follow only some of the children.

## Key insight

A node is a leaf because of the given tree, not because of what is left after a removal. So one check per child decides everything: does this child have children of its own?

## Questions that lead there

1. Show `question`. The list starts 1, 2, 2, 3. Which of these is a count, and which are values?
2. How can you tell from a node's entry that it is a leaf?
3. Where in the list does the entry of the last node start? How would you find it with no cleverness? Show `from-the-front`, then step through it.
4. How many entries do you step over in total for 50,000 nodes? Which work is repeated?
5. When you finish one entry, whose entry comes next? Show `read-once`, then step through it.
6. After that pass, how does a leaf look in the lists of children?
7. You are at a kept node. What do you ask about each of its children? Show `check-children`, then step through it.
8. Node 8 loses its only child. Should it go too? Let them answer, then show `second-look`.
9. Which node does no parent check for you?

## Traps

- **Looking for leaves a second time.** A parent that lost all its children stays. Ask what it had in the given tree. Let them run `mixed`.
- **Forgetting the root.** Ask what the answer is when the tree is one node. Let them run `lone-root`.
- **Mixing up counts and values.** An entry is as long as its count, plus one place for the count itself. Let them run `example-1` and say which numbers are counts.
- **Walking down with recursion.** The tree can be one path of 50,000 nodes, which is too deep for the call stack in some languages. Let them run `chain-deep`.

## Prerequisites

- Lists of lists.
- What a tree is: root, parent, child, leaf, level.
- Walking a tree one level at a time.
