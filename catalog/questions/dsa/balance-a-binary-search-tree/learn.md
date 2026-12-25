## Pattern

Read a search tree in order to get its values in a row, then use divide and conquer: the middle of each range becomes a node.

## Key insight

The old shape doesn't matter, only the values do. With the values in a row from smallest to largest, the middle one leaves sides that differ by at most one value. Build each side the same way, and no node's two sides differ by more than one level.

## Questions that lead there

1. Show `question`. Which node breaks the rule, and how high is each of its sides?
2. Does the answer have to keep anything of this shape? What must stay the same?
3. Suppose you add the values to an empty search tree, level by level from the old one. Where does each value land?
4. If you could pick any value as the root, which one leaves the two sides closest in count? What would make it easy to find?
5. Where is the smallest value in a search tree, and which one comes after it? Show `read-in-order`, then step through it.
6. Why does a node have to wait on `pending`? What has been read by the time it is taken off?
7. The values are in a row now. The root is the middle one. What is left to build on each side?
8. Show `build-from-middle`, then step through it. In a range of two values, which one becomes the node? Would the other one work too?
9. What do `lo` and `hi` look like when a range is empty?
10. If two sides differ by at most one value, how far apart can their heights be?

## Traps

- **Keeping the old shape.** The code adds the values to an empty tree in level order. Ask what goes in first, a parent or its child. Let them run `right-chain-seven`.
- **Splitting by value, not by count.** The code picks the value nearest to halfway between the smallest and the largest. Ask how many values land on each side. Let them run `wide-gap-trap`.
- **Losing a value at the end of a range.** The left side stops at mid - 1 although hi is already one past the end. Ask which positions the left side should cover. Let them run `two-nodes`.
- **Putting the root in the right side again.** The right side starts at mid, not mid + 1. Ask what a range of one value turns into. The calls never end, even on `single-node`.

## Prerequisites

- Binary search trees: smaller values left, larger values right.
- The height of a tree.
- A stack: the last item put on is the first taken off.
- Recursion on a range of positions.
