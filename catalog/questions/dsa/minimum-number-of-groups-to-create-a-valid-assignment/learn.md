## Pattern

Counting how many balls each number has, then fixing the smallest box size and solving each number on its own.

## Key insight

Once the smallest box holds `size` balls, every box holds `size` or `size + 1`. Then the numbers don't affect each other. Each needs its count over `size + 1`, rounded up, in boxes, and the size fails if those boxes can't all get `size` balls. The rarest count is the biggest size possible, so there are few sizes to try.

## Questions that lead there

1. Show `question`. Does the order of the balls matter? What do you need to know about each number?
2. Suppose the emptiest box holds 1 ball. How many can the other boxes hold?
3. At that size, how many boxes do three balls need at least? Do the other numbers change that? Show `two-sizes`, then step through it.
4. After each box gets its one ball, one ball is spare. Why is there always room on top?
5. Now take 5 balls and boxes of 3 or 4. What goes wrong with one box? With two? Would three help?
6. How big can the smallest box be? Which number decides?
7. Which sizes would you try, and what do you keep? Show `every-size`, then step through it.
8. Stop at size 3. Why is the whole size out? Why not stop the search there?
9. How many counts do you look at in all, for 100,000 balls? Think of the rarest count times how many numbers there are.
10. Could you skip the search and use the rarest count as the box size? Show `rarest-only`, then step through it.

## Traps

- **Using only the rarest count as the box size.** Leftover balls end up in a box that is too small. Let them run `fixed-size-trap`, then step through the picture of the shortcut.
- **Stopping at the first size that fails.** Size 3 fails, but size 4 gives fewer boxes than size 2. Let them run `example-4`.
- **Rounding down.** Two equal balls would need no box at all. Let them run `two-same`.
- **Leaving out the rarest count itself.** Ask what the biggest possible smallest box is. Let them run `example-1`.
- **Forgetting to check that the boxes can be filled.** A total can look small and still be impossible. Let them run `random-few-numbers`.

## Prerequisites

- Counting with a hash map.
- Whole-number division, and rounding it up.
