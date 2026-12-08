## Pattern

Count first, then find the top few by count. Ordering by count does not need a full sort.

## Key insight

Counts are small whole numbers, never more than the length of the array. Grouping values by count lets you read the most frequent ones from the top without sorting.

## Questions that lead there

1. How many distinct values could there be, and do you need all of them in order?
2. What is the largest count a value could have?
3. If you grouped values by count, where would the most frequent ones sit?
4. How do you know when to stop reading?
5. Why does the answer not depend on the order in which values were first seen?

## Traps

- **First seen.** Ask whether the first value you meet has to be the most frequent. Let them run `trap-first-seen`.
- **Largest value.** Ask whether size and frequency are related. Let them run `trap-largest-value`.
- **Going past k.** Ask how many values you return. Let them run `stop-at-k`.

## Prerequisites

- Counting with a map or dictionary.
- Sorting, and what it costs.
- Arrays indexed by number.
