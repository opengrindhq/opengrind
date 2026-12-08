## Pattern

Count by value: group equal numbers, then count the combinations of values that hit a target.

## Key insight

Equal values can be swapped for each other, so only the number of copies of each value matters. A triple of values turns into a product of counts, with a choose step for each value that repeats.

## Questions that lead there

1. Write the three-loop version. How many triples does it check when there are 3,000 values?
2. Which values can appear at all? What is the range of possible values?
3. If you know how many times each value appears, can you count triples without visiting each index triple?
4. What changes in the count when the same value shows up two or three times in one triple?
5. How many distinct pairs of positions does a value that appears four times have?

## Traps

- **Multiplying counts for repeated values.** Ask: "If the same value is used twice, how many distinct pairs of its positions are there?" Let them run `equal-values-trap`.
- **Choosing a pair from the larger repeated value.** Ask: "With the values 1, 5, 5, 5, how many ways make 11?" Let them run `low-then-pair`.
- **Forgetting the modulo.** Ask how big the count gets when all 3,000 values are 100. Let them run `hundred-all`.

## Prerequisites

- Counting occurrences with an array or a map.
- Choosing k items from n, and multiplying independent counts.
- Sorting or ordering values so each combination is counted once.
