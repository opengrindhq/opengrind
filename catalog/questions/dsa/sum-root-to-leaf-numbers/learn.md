## Pattern

Depth-first search with a value carried down: each node hands its children what they need to know about the path so far.

## Key insight

A node's number is its parent's number times ten, plus its own digit. So work it out once, on the way down, and add it to the total only at a leaf.

## Questions that lead there

1. Show `question`. Which numbers does this tree spell, and where does each one end?
2. At a leaf, you can't look back up. How could the digits above it get there with you?
3. Show `write-text`, then step through it. What does a child's text copy from its parent?
4. Which nodes add something to the total? How do you tell such a node from the others?
5. What if we check only for a left child? Show `early-stop`, then step through it. Which number was cut short, and why?
6. In a chain of 1000 nodes, how many digits do all the texts hold together?
7. You have the number 43 and want 436. How do you get there with arithmetic, and no text?
8. So what does a child need from its parent? Show `one-sum`, then step through it.
9. Both children of node 3 start from 43. How often was 43 worked out?

## Traps

- **Taking a node with one child for a leaf.** Ask: "What is below the node that has only a right child?" Let them run `right-only-trap`.
- **Reversing the digits.** Ask: "On the path 1, 2, which digit counts for more?" Let them run `digit-order-trap`.
- **Adding at every node.** Ask what a node in the middle of a path adds to the total. Let them run `left-chain`.

## Prerequisites

- Binary trees: a node has a left child and a right child, and either may be missing.
- A stack: the last item put on is the first one taken off.
- Place value: writing a digit at the end of a number multiplies the rest by ten.
