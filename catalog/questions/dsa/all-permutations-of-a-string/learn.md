## Pattern

Build an answer one choice at a time. Make a choice, go on from there, then undo it before trying the next choice.

## Key insight

Each position takes one letter that is not used yet. The set of all words is the tree of those choices, so walking every branch lists every ordering once. Undoing a choice is what lets the next branch start from the same place.

## Questions that lead there

1. How many choices are there for the first position of a three-letter word? For the second?
2. After the first letter is fixed, what is left to choose from? Is that a smaller version of the same problem?
3. What must be true about a letter when you go back up the tree, so the next branch sees the right letters?
4. If two letters are the same, do the two branches give the same word? Does the task want one word or both?

## Traps

- **Removing repeats with a set at the end.** Ask how many words a set keeps from aabb. Let them run `two-pairs`.
- **Skipping a letter equal to the one before it, without checking whether that one is still free.** Ask what happens to the two q's in qq. Let them run `two-same-letters`.

## Prerequisites

- Recursion on a smaller problem.
- Using a list of flags to track which items are in use.
- Undoing a change before the next loop step.
