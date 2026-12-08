## Pattern

Remember one side in a form that answers quick questions, then check each value of the other side against your memory.

## Key insight

Every value in one tree has exactly one partner that would make the target: the target minus the value. If the first tree's values sit in a set, each check is a single lookup, so the second tree is read once.

## Questions that lead there

1. For one value in the second tree, which single number would complete the pair?
2. Where could that number be, and how long does it take to look it up?
3. If each search walks the whole other tree, how many steps is that in total?
4. What could you build once, before the searches, so that each lookup is quick?
5. Should two values from the first tree ever be checked against each other?

## Traps

- **Pairing two values from the same tree.** Let them run `same-tree-trap`: two values in the first tree add up to the target, but that is not a pair.
- **Skipping a partner that equals the value.** Let them run `half-target-trap`: the same number can be taken once from each tree.

## Prerequisites

- Binary search trees: smaller values on the left, larger on the right.
- Sets, and checking whether a value is in one.
- Walking a tree with a stack instead of recursion.
