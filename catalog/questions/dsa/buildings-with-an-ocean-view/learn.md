## Pattern

Scan from one end and keep a running maximum, so each item is judged against everything already passed with one comparison.

## Key insight

A building that rises above the tallest one to its right rises above all of them, and one that doesn't is blocked by it. Walking from the right, one number holds that tallest height.

## Questions that lead there

1. Show `question`. Building 1 is taller than building 2. Can it see the ocean?
2. What is the simplest way to decide for every building? Show `check-each`, then step through it.
3. Look at row 0 of the grid. Why can't building 0 stop early?
4. If the heights fall from left to right, how many looks is that for 100,000 buildings?
5. Take building 1 again. If you could ask for just one fact about the buildings to its right, what would it be?
6. Which way should you walk, so that you already know that fact at each building?
7. What should the number be before you have passed any building? Show `clear-the-tallest`, then step through it.
8. Building 3 is level with the shading. Does it have a view?
9. In what order did the positions come out, and what do you do about it?
10. Show `skipped-pairs`, and ask why each crossed pair can't change the answer.

## Traps

- **Looking only at the next building.** Ask: "What if a taller building stands two places to the right?" Let them run `next-only-trap`.
- **Counting an equal height as a view.** Ask what the statement says about equal heights. Let them run `equal-pair`.
- **Forgetting the order of the answer.** Ask what order the positions were collected in. Let them run `two-falling`.

## Prerequisites

- Arrays and a single pass over them, from either end.
- Keeping a value up to date while you scan, such as a maximum.
