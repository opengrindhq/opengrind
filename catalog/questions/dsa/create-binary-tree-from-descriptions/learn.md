## Pattern

Build a tree from its links: keep one node for each value, and find the root as the one value left over.

## Key insight

A value always means the same node, so a map from value to node turns each description into two lookups and one link. Every value except the root's appears as a child somewhere. Cross out the children, and the root is what remains.

## Questions that lead there

1. Show `question`. What does one line tell you, and what does it not tell you?
2. The lines come in any order. When you read a value, how do you know whether you made its node already?
3. Suppose you keep the nodes in a list and search it. Show `scan`, then step through it. How do the rows change as the list grows?
4. How many reads could that be for 10,000 descriptions?
5. What if you skip the search and make a new node for every child? Show `second-copy`, then step to the third line. Where did 7 go?
6. So what must be true of a value every time it appears? What could hand you its node in one step?
7. Which node of a tree has no parent? How would the list alone show you which value that is?
8. Show `one-node`, then step through it. What does each cross say, and why can only one value be left at the end?

## Traps

- **First parent as the root.** Ask: "Can the first parent in the list be a child in a later line?" Let them run `root-listed-last`.
- **A second node for the same value.** Ask: "This child was a parent earlier. What hangs under it already?" Let them run `root-listed-last`.
- **Sides swapped.** Ask: "Which value of is_left means the left child?" Let them run `swapped-sides-trap`.

## Prerequisites

- Binary trees, with left and right children.
- Maps and sets, which find a value in one step on average.
