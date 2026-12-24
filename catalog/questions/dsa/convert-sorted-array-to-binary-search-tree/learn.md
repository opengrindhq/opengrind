## Pattern

Divide and conquer: take the middle of a range as the root, then build each half the same way.

## Key insight

The increasing order already says which side of the root every value goes on. The only choice is the root. The middle value splits the rest as evenly as possible, so the two sides end up with nearly the same height.

## Questions that lead there

1. Show `question`. What two rules must the tree follow?
2. Add the values one by one, from left to right. Which side does each new value go to? Show `chain`, then step through it.
3. At which step does the tree stop being balanced? Which node breaks the rule?
4. Suppose you choose 0 as the root. How many values must go on its left, and how many on its right?
5. Which root makes those two counts as close as they can be?
6. The root is placed. What is left to build on each side, and how is it like the question you started with?
7. Show `middle`, then step through it. In a range of two values, which one becomes the node? Would the other one work too?
8. What do `lo` and `hi` look like when a range is empty?
9. If two sides differ by at most one value, how far apart can their heights be?

## Traps

- **Adding values in order.** Ask what shape the tree has when each new value is larger than all the ones before. Let them run `rising-trap`.
- **Stopping one value too early.** The code gives up when the two ends meet. Ask how many values such a range holds. Let them run `single`.
- **Looking for the one right tree.** With `[4, 8]`, ask which value can be the root. Both can. Let them run `example-2`.
- **Copying each half into a new list.** It gives the right tree. Ask what all the copies cost, and what two numbers could replace them.

## Prerequisites

- Binary search trees: smaller values left, larger values right.
- The height of a tree.
- Recursion on a range of positions.
