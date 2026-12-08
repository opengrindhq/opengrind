## Pattern

Splitting a set in two toward a target, when the set is too big to try every split. Each part is listed on its own, and the two lists are then matched.

## Key insight

Every split is one subset from the left and one from the right. Each side has few subsets, so both can be listed. Sorted lists turn the matching step into quick searches.

## Questions that lead there

1. How many ways are there to choose n of 2n numbers? Would trying them all finish when n is 15?
2. Does the first group's sum matter, or only the gap? How is the gap written in terms of that sum?
3. If you split the numbers into two smaller sets, what can you list for each one cheaply?
4. How many sums does one smaller set produce, and how would you keep the sums grouped by how many numbers they use?
5. Once both lists are sorted, how do you find the best partner for one value quickly?

## Traps

- **Ignoring the group size.** Ask whether both groups must have the same number of items. Let them run `ignore-size-trap`.
- **Biggest first, greedily.** Ask whether an early choice can ever be undone by a later number. Let them run `greedy-trap`.

## Prerequisites

- Subsets, and writing a subset as a bit mask.
- Sorting, and binary search over a sorted list.
