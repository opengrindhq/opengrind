## Pattern

A complete tree stored in a list. A node's position in the list gives the positions of its children, so no search is needed.

## Key insight

The tree is filled in list order with no gaps, and each parent takes the next two places in turn. So the children of position i are at 2i + 1 and 2i + 2, when those positions exist.

## Questions that lead there

1. Show `question`. Which values are directly under the root, and why those two?
2. Where would a seventh value go? How did you find that spot?
3. How would you place every value that way, starting from the root each time? Show `search-again`, then step through it.
4. Look at the rows of looks. Which looks told us nothing new? How many looks would 100,000 values need?
5. Show `child-places` up to the positions. How does a node's place in the tree compare with its place in the list?
6. The root's children take two places. Whose children come next, and after them? Step through the colours.
7. How many places are filled before the children of position i? So where are they? Show the rule.
8. How would you build the tree now, without searching? Show `link-children`, then step through it.
9. What has to be checked before each link? Why isn't one check enough for both sides?
10. Which position is the last one with a child? Show `stops-early`, then step through it.

## Traps

- **Stopping the loop one parent early.** Ask: "How many nodes have a child when there are four values?" Let them run `four-negative`.
- **One check for both children.** Linking only when the right child exists loses the last value on an even count. Let them run `two-values`.
- **Finding a child by its value.** Looking up the first place that holds the value picks the wrong node when values repeat. Let them run `duplicates-seven`.
- **Children at 2i and 2i + 1.** That is the rule when counting starts at 1. Here the root would become its own left child. Ask where position 0 would send its left link.

## Prerequisites

- What a binary tree node holds: a value, a left child and a right child.
- Lists, positions that start at 0, and a single pass over a list.
