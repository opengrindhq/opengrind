## Pattern

Build a heap in place: start from the last parent and work back to the root, so the parts under each node are ready before you reach it.

## Key insight

When both parts under a node are already heaps, only the node's own value can be wrong. Let it sink past its larger child until no child is larger. Most values start near the bottom, so most can sink only a little, and the total is O(n).

## Questions that lead there

1. Show `question`. Position 1 holds 1. Where in the row are its children? Is it too small?
2. Is one value on its own a max-heap? If we add a second value under it, what might we have to do?
3. Show `one-at-a-time`, then step through it. When 6 swaps with 3, why is the other child still fine?
4. How far can one value climb? Which level has the most values, and how far is that from the root?
5. Now look for heaps that are there before we do anything. Which positions have no children?
6. Show `from-last-parent` at its start. Which position should we repair first, and why not the root?
7. Step until position 1 is green. Why did 5 move up and not 2?
8. At the root, both parts under 3 are green. Which value is the only one that can be wrong?
9. Step once more. 6 is on top. Are we finished? Step to the end.
10. Show `one-swap-only` and step to the end. Which parent did the code never look at again?
11. Show `swaps-by-level`, first one tree, then the other. Which level holds half the values, and how many swaps does it need in each?

## Traps

- **Swapping only once.** Ask: "Is the value you moved down large enough for its new place?" Let them run `cascade`.
- **Skipping the root.** Ask: "Does position 0 have children? Does your loop reach it?" Let them run `root-too-small`.
- **Going from the root forward.** Ask: "Are the parts under the root heaps yet?" Let them run `ascending`, where 3 ends up on top of 7.
- **Reading past the end.** The last parent may have only one child. Ask what `2 * i + 2` is there. In Python, let them run `pair`.

## Prerequisites

- Arrays, and swapping two positions.
- A binary tree: root, parent, child and level.
- Why a tree of `n` values, filled level by level, has about log₂ n levels.
