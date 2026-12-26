## Pattern

Work out what a free operation lets you ignore, then decide for each value on its own whether to keep it.

## Key insight

Deleting closes the gap, so any numbers you choose can become one run. Only which values you keep matters. A positive value raises the sum, but a run can hold it only once. So add up the set of positive values. If nothing is positive, the best run is the largest number alone.

## Questions that lead there

1. Show `question`. What is the best run if you delete nothing? Show `gather`, then step to its first sum.
2. Why is the first -2 in that run? What happens to its neighbours if you delete it? Step on and check.
3. Would you ever keep a negative number when a positive one is there? Step to the row with sum 13.
4. What happens if you delete a positive number as well? Step to the end of `gather`.
5. So which numbers can you bring together into one run?
6. The list is now 1, 2, 2, 3. Which numbers do you keep? Show `collect`, then step through it.
7. Why can no run beat the sum of the set?
8. What do you return when every number is negative? Show `none-positive`, then step through it.
9. What does a 0 change?
10. Would a sliding window over the list have worked? Show `window`, then step through it.

## Traps

- **Sliding a window over the list.** Ask: "Can the window keep the 1 and the 3 and leave out a 2 between them?" Let them run `window-trap`, which expects 6. The window reaches only 5.
- **Adding every positive number.** Ask: "Can a run hold both 2s?" Let them run `positives-trap`, which expects 5. Counting both 2s gives 7.
- **Returning 0 when nothing is positive.** Ask: "Can you delete everything?" Let them run `all-negative`, which expects -2.

## Prerequisites

- A hash set: adding a value it already has changes nothing.
- Finding the largest number in a list.
- A run, also called a subarray: elements that stand side by side.
