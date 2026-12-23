## Pattern

Read a search tree in sorted order, then binary search for the best window of `k` neighbours.

## Key insight

In sorted order, the `k` nearest values sit side by side. Moving that window one place right swaps its first value for the one just after it. Whichever of the two is nearer to the target rules out every window on one side.

## Questions that lead there

1. Show `question`. Which three values are nearest to 18, and how do you know?
2. How would you find them with no cleverness at all? Show `measure-all`, then step through it.
3. What does that sort ignore about the tree?
4. Could you search for 18 and keep only the values on the way? Show `path-misses`, then step through it. Which value does it miss, and why?
5. In what order would you visit a search tree to meet the values smallest first? Show `walk-in-order`, then step through it.
6. Look at the green values in the last row. Why can there never be a gap between the nearest ones?
7. Slide a window of `k` values one place right. Which values change?
8. If the value that joins is farther away than the one that leaves, what can you say about every later window?
9. So which window should you look at first? Show `pick-window`, then step through it.
10. Which part of the work is the largest now?

## Traps

- **Only the search path.** Ask which nodes the search for the target never looks at. Let them run `path-only-trap`.
- **Only values from the target upward.** Ask what happens when a value just below the target is nearer. Let them run `one-side-trap`.
- **Comparing with the window's last value.** Ask which value the next window takes in. It is the one just after this window. Let them run `single-nearest`.
- **A target outside the tree's values.** Ask where the window ends up when the target is above every value. Let them run `far-above`.

## Prerequisites

- Binary search trees, and the in-order walk with a stack.
- Binary search on a sorted list.
