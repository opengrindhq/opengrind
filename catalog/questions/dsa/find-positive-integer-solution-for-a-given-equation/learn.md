## Pattern

Staircase search, a form of two pointers: start at the top right corner of a grid of pairs, and let each call finish a whole row, a whole column, or both.

## Key insight

From `x = 1` and `y = 1000`, `x` can only go up and `y` can only go down. So a value that is too big rules out its `y`, one that is too small rules out its `x`, and a match rules out both.

## Questions that lead there

1. Show `question`. What happens to the value when `x` goes up? When `y` goes up?
2. How would you find every pair with no cleverness at all? Show `every-pair`, then step through it. How many calls is that?
3. Fix one `x`. How many different `y` can give the target, and why?
4. How could you find that `y` without trying them all? Show `halving`, then step through it.
5. For `x = 1`, the value at `y = 7` was too big. What does that say about `y = 7` when `x` is 2, or 3?
6. Now choose where to call first. Show `corners` up to the top left call. The value is too small, so which pairs are ruled out?
7. Try the top right instead. It is too big, so what can you say about its column? Show the second call.
8. And if it had been too small, what would be ruled out?
9. If the value matches, can any other pair in the same row or column match too?
10. What is left after ruling out a row or a column, and which pair comes next? Show `walk`, then step through it.
11. How does the walk know it is done, and that no answer was missed?
12. How many calls can the walk make at most?
13. What goes wrong if the walk returns at its first match? Show `stops-early`, then step through it.
14. Can the first number of an answer be the bigger one? Show `stops-past-y`, then step through it.

## Traps

- **Stopping at the first match.** Ask whether two pairs can give the same value. Let them run `sum-two-answers` and watch which pair it never calls.
- **Assuming the first number is never the bigger one.** Ask whether every formula must treat x and y the same way. Let them run `cube-plus-y-swap` and see where the walk ends.
- **Forgetting to move after a match.** Ask which pair the next pass will call. Let them run `one-pair-tiny`: the loop never ends.
- **Starting with both numbers at 1.** Ask which number to move when the value is too small. Raising only x misses the pair 1, 2 on `sum-two-answers`.

## Prerequisites

- Binary search on a range of numbers.
- Reading a pair `x`, `y` as a row and a column of a grid.
