## Pattern

Turn the cells into step counts on one line, then pick the target with the least total distance. That target is the median, and sorting finds it.

## Key insight

A move never changes a cell's remainder, so the remainders must all match. After that, lift the target by one: every larger step count gets one move nearer and every other one gets one move further. So only the number of cells on each side matters, and the total stops falling at the middle step count.

## Questions that lead there

1. Show `question`. What can a cell turn into after one move? After ten?
2. What does a move do to the remainder when you divide the cell by x?
3. So when is there no answer at all? Show `mismatch`, then step through it.
4. If the remainders match, what is left that tells the cells apart? Show `to-steps`, then step through it.
5. How many moves does a cell with step count 5 need to reach step count 2?
6. How would you find the best target with no cleverness at all? Show `every-target`, then step through it.
7. How many distances is that for 100,000 cells and 10,000 targets?
8. Show `slide` at its start. Lift the target by one. Which cells get nearer, and which get further? By how much?
9. So what decides whether the total falls or rises? Step through `slide`. Where does it turn?
10. Would the best target change if the largest cell were ten times larger?
11. How do you find that spot when the cells come in any order? Show `add-up`, then step through it.
12. With an even number of cells there are two middle ones. Does it matter which you take?

## Traps

- **Averaging the step counts.** Ask: "What does one huge cell do to the average?" Let them run `skewed-row`.
- **Forgetting the remainder check.** Ask whether two cells with different remainders can ever meet. Let them run `mixed-remainders`.
- **Counting distance in raw values.** A move covers x at once, so a gap of 1,000 can be one move. Let them run `wide-gaps-row`.
- **Taking the middle without sorting.** Ask what a cell's place in the grid says about its size. Let them run `example-4`.

## Prerequisites

- Remainders and integer division.
- Sorting a list and reading an item by its position.
- Absolute value as a distance.
