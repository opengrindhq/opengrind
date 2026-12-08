## Pattern

Rebuild a tree from its values by choosing a root that splits the rest evenly.

## Key insight

The values alone decide what a good tree looks like. If the root is the middle value of the values in order, each side gets about half of them, so neither side can be much taller than the other.

## Questions that lead there

1. What does a balanced tree need at its root? What must be true of the sizes of the two sides?
2. If the values were in a row from smallest to largest, which one would you put at the top?
3. Once you have a root, what is each side? Is it the same kind of problem as the whole?
4. What happens to the height if the root is always the first value in the row?

## Traps

- **Keeping the old shape.** Ask: "If the values arrive in increasing order, what does reinserting them build?" Let them run `right-chain-seven`.
- **Splitting by value.** Ask: "How many values sit below your root, compared with how many sit above it?" Let them run `wide-gap-trap`.
- **Repeating the root.** Ask which side the root belongs to. Let them run `two-nodes`.

## Prerequisites

- Binary search trees: smaller values go left and larger values go right.
- Recursion on halves of a range.
- Tree heights, and what it means for a tree to be balanced.
