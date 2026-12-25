## Pattern

Sort the values, then compare neighbours only. The closest pair in a list always ends up side by side.

## Key insight

A value lying between two others splits their gap into two smaller ones. So the closest pair has nothing between its members, and after sorting they are neighbours. That leaves `n - 1` gaps to measure in place of every pair.

## Questions that lead there

1. Show `question`. What is the gap between two values, and how many pairs do you have to return?
2. How would you find the smallest gap with no cleverness at all? Show `every-pair`, then step through it.
3. What do two green cells in the grid mean for the answer?
4. How many pairs is that for 100,000 values?
5. Show `value-between` up to the gap of the outer two. Could 6 and 13 be the closest pair when 9 is in the list?
6. Now show the two gaps inside it. What does that say about any pair with a value between its members?
7. So which pairs are left, and how do you get them side by side in a list?
8. Show `smallest-gap`, then step through it. Why can the rest of the row be crossed out?
9. You know the smallest gap. How do you return every pair that has it? Show `collect`, then step through it.
10. Do the collected pairs still need sorting? Why not?

## Traps

- **Comparing neighbours in the order given.** Ask whether values next to each other in the input are next to each other in size. Let them run `unsorted-neighbours-trap`.
- **Returning only one pair.** Ask how many pairs share the smallest gap. Let them run `one-pair-trap`.
- **Keeping old pairs when a smaller gap turns up.** In a single walk that collects as it goes, ask what must happen to the pairs already collected. Let them run `tight-middle`.
- **Sorting numbers as text.** In JavaScript, a sort with no comparator puts -2 before -7. Let them run `two-negatives`.

## Prerequisites

- Sorting a list of numbers.
- Walking a list once and comparing each value with the next.
