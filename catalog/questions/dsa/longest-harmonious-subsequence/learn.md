## Pattern

Only two neighbouring values matter at a time. Gather the elements by value, then compare neighbours.

## Key insight

A harmonious subsequence uses exactly two values that differ by one, and it can keep every copy of both. So for each value, the best answer is the pair of its tally and its neighbour's tally. The order of the list does not matter.

## Questions that lead there

1. Which values can a harmonious subsequence contain?
2. If you fix the two values, does the order of the list affect the length?
3. How many copies of each value are in the list?
4. For one value, which other value could it pair with, and how many copies does that give?
5. Do you need to try every pair, or only pairs that already exist in the list?

## Traps

- **Equal values.** Ask whether a list of sevens has a spread of one. Let them run `equal-only-trap`.
- **The popular value.** Ask whether the most common value must be in the best pair. Let them run `popular-value-trap`.

## Prerequisites

- Counting occurrences with a map.
- Comparing neighbouring values in a sorted list.
