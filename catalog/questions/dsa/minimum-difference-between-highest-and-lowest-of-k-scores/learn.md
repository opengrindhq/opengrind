## Pattern

Sort, then a fixed-size sliding window: measure every block of `k` neighbours.

## Key insight

Only a group's lowest and highest scores decide its spread. Fix the lowest score. The next `k - 1` scores in sorted order keep the highest as low as possible. So the best group for each lowest score is a block of `k` neighbours, and only those blocks need comparing.

## Questions that lead there

1. Show `question`. Pick any three scores. Which two of them decide the spread?
2. How would you find the smallest spread with no cleverness at all? What goes wrong with 1,000 scores?
3. Say 2 is the lowest score of your group. Which two other scores keep the highest as low as possible?
4. Show `groups`, then step through it. Why does each grey row lose to the blue row with the same lowest score?
5. What do all the blue rows have in common? Which order of the scores makes them easy to find?
6. Once the scores are sorted, which two scores of a block do you subtract?
7. Show `blocks`, then step through it. At each step, ask for the spread before moving on.
8. How many blocks are there for five scores and `k = 3`? Where does the last one start?
9. Suppose someone has a group with a hole in it. Which block is at least as good, and why?

## Traps

- **Forgetting to sort.** Show the unsorted picture and ask why 2 and 4 are never measured together. Let them run `unsorted-window-trap`.
- **Taking the smallest gap.** Show the smallest-gap picture and ask how many scores a gap covers, and how many a group of three needs. Let them run `k-greater-than-two-trap`.
- **Stopping one block early.** Ask where the last block starts, and whether the loop reaches it. Let them run `last-window-best`.

## Prerequisites

- Sorting a list of numbers.
- Positions counted from zero, and finding the end of a block from its start.
- Keeping the smallest value seen so far in a loop.
