## Pattern

Depth-first search with a value carried down: each node hands its children the number its path spells so far.

## Key insight

Writing one more bit at the end of a binary number doubles it and adds the bit. So a node's number comes from its parent's in one step, and only a leaf's number is counted.

## Questions that lead there

1. Show `question`. Which paths does this tree have, and what number does each one spell?
2. At a leaf, you can't look back up. How could the bits above it get there with you?
3. The path 1, 0 spells 2. Add a 1 at the end. What happened to the two old bits?
4. Show `new-bit`, then step through it. What does each row need from the row above it?
5. So what does a child need from its parent?
6. Which nodes add something to the total? How do you tell such a node from the others?
7. What should a missing child hand back?
8. Show `carry`, then step through it. Where does each sum come from?
9. What if the root's bit were worth the least? Show `upside-down`, then step through it. Which two leaves are correct, and why?

## Traps

- **Reading the bits upside down.** Ask: "Which bit is worth the most, the root's or the leaf's?" Let them run `balanced-mix`.
- **Stopping at the first leaf.** Ask: "How many leaves does this tree have, and what happens to the rest?" Let them run `all-ones-fork`.
- **Taking a node with one child for a leaf.** Ask: "Does the path end at a node that still has a right child?" Let them run `skew-right`.
- **Adding at every node.** Ask what a node in the middle of a path adds to the total. Let them run `example-2`.

## Prerequisites

- Binary trees: a node has a left child and a right child, and either may be missing.
- Recursion: a function that calls itself on each child and uses what comes back.
- Binary numbers: what a bit at each place is worth.
