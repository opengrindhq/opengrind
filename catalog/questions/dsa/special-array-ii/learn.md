## Pattern

Answer many range questions by precomputing a running count, so each range costs two lookups.

## Key insight

A range fails only because of a bad pair inside it. Pairs outside the range don't matter. If you count the bad pairs up to each index, the count for any range is a difference of two stored numbers.

## Questions that lead there

1. For one query, which neighbouring pairs decide the answer?
2. Does a bad pair just outside the range change the answer for that range?
3. If the array were all even numbers, how would you answer a query fast?
4. What do you need to store so that a query takes constant time?
5. Two running counts are subtracted for a range. What does their difference mean?
6. Could you answer a query by comparing only its two ends?

## Traps

- **Checking only the ends.** Ask whether two evens can sit side by side inside a range whose ends differ. Let them run `ends-differ-middle-bad`.
- **Checking the whole array.** Ask whether a bad pair after the range should change its answer. Let them run `bad-pair-outside-range`.
- **Dropping the first pair.** Ask whether the pair joining the range's first two elements is counted. Let them run `equal-pair`.
- **Counting the pair just before the range.** Ask whether the pair that ends at the range's first index belongs to it. Let them run `bad-pair-in-middle`.

## Prerequisites

- Arrays and parity, that is, whether a number is even or odd.
- Prefix sums: storing a running total so any range sum is a difference.
