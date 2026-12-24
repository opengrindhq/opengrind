## Pattern

Divide and conquer: choose the root, make every tree for each side on its own, then join every pair. The answer is a full list, so each tree must be made exactly once.

## Key insight

Once the root is chosen, the search rule decides which values go left and which go right. Each side is the same question on a smaller range. The sides don't affect each other, so every left tree goes with every right tree.

## Questions that lead there

1. Show `question`. Why are there exactly two trees for two values?
2. Put 3 at the root of the values 1 to 5. Which values must go left, and which right?
3. Show `pairs` at its first stage. Keep the left side. What else could the right side look like?
4. Step to the end of `pairs`. With 2 left shapes and 2 right shapes, how many trees have 3 at the root? Can two of them be the same?
5. How would you find all the trees for one side, say 4 to 5? What question is that?
6. When does the asking stop? What should a range with no values give?
7. Show `two-values`, then step through it. What would happen if the grey boxes gave no tree?
8. For three values, how many trees have 1 at the root? How many have 2, and how many have 3?
9. Show `three-values`, then step through it. At which steps does one root get two trees, and why?
10. Why is no tree missing, and why does none appear twice?

## Traps

- **Taking only one right side.** Ask: "For root 1 with n = 3, how many shapes can the right side take?" Let them run `n-three`: 4 trees come back instead of 5.
- **Returning no trees for an empty range.** Ask what a node with no children is joined from. Let them run `single-node`: the answer is an empty list.
- **Pairing the sides in step.** Joining the first left tree with the first right one, the second with the second, and so on drops pairs. Let them run `n-three`: 3 trees come back.
- **Inserting the values in every order.** The orders 2, 1, 3 and 2, 3, 1 build the same tree. Let them run `n-three`: 6 trees come back, one of them twice.

## Prerequisites

- Binary trees and the search-tree order.
- A function that calls itself and returns a list.
- Two nested loops that join every item of one list with every item of another.
