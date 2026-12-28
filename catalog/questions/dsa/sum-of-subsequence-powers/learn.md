## Pattern

Turn a sum of smallest gaps into counts: for each possible gap, count the groups that keep at least that gap, with a table over the sorted values.

## Key insight

A group with power p has p boxes stacked up. Counting the boxes in layers needs only the number of groups that reach each height. That number comes from building groups in sorted order, where only the last value matters.

## Questions that lead there

1. Show `question`. What is the power of the tinted group, and which two values decide it?
2. If you put a group in order, which gaps do you need to look at? Show `one-by-one`, then step through it.
3. How many groups of 25 are there in 50 values? Can we visit them all?
4. The answer is the number of filled boxes. How else could you count those boxes?
5. What has to be true of a group for its column to reach height t?
6. At which heights can the number of columns change? Show `layers`, then step through it.
7. Why is a layer's height the step up from the last gap, and not the gap itself?
8. Now count the groups for one gap. If you add values from smallest to largest, what must you know about the group so far?
9. Which shorter groups can the largest number join? Show `chains`, then step through the first gap.
10. The blue boxes always start at the left. How do you avoid adding them up again for every number?

## Traps

- **Reading gaps in the order picked.** Ask: "Which two values of 1, 10, 2 are closest?" Let them run `unsorted-trap`.
- **Multiplying the count by the gap itself.** Ask which boxes were already filled at the last stop. Let them run `example-4`.
- **Asking for gaps strictly bigger than t.** Ask whether a group with power exactly t reaches height t. Let them run `example-1`.
- **Dropping repeated values.** Two equal values at different positions make different groups. Let them run `example-3`.

## Prerequisites

- Sorting, and binary search in a sorted list.
- A table that builds counts from smaller counts.
- Running totals of a list.
