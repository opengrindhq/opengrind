## Pattern

Two pointers from opposite ends of a sorted list, where each sum drops at least one value. A match drops every copy of both values.

## Key insight

The smallest value left has its best chance with the largest one left. If even that sum is too small, the smallest value is finished. The same holds the other way for a sum that is too big.

## Questions that lead there

1. Show `question`. Which pairs of values can you see, and what does the answer look like?
2. How would you find them all with no cleverness? Show `every-pair`, then step through it.
3. The value 2 appears three times. How many pairs did it make, and why not one?
4. How many sums is that for 100,000 values?
5. Go back to the sorted list. Add the smallest and the largest value. If the sum is too big, which of the two can't be in any pair?
6. How many cells of the grid does that one sum settle? Show `walk-in`, then step through it.
7. What is different when a sum hits the target? Can either value be in another pair?
8. Now let values repeat. What goes wrong if both ends just move in by one? Show `skips-copies`, then step through it.
9. If there are two copies of one value and three of the other, how many pairs is that?
10. What if both ends hold the same value? What must every value between them be? Show `repeats`, then step through it.
11. Why does a sum never have to be tried twice?

## Traps

- **Moving both ends in by one after a match.** The other copies lose their partners. Ask how many pairs one 2 makes with three 5s. Let them run `mixed-runs`: it finds two pairs of the six.
- **No separate case for equal values.** Counting copies from both sides counts the same block twice, and multiplies it by itself. Let them run `example-2`: it gives nine pairs instead of three.
- **Pairing a position with itself.** This happens in the every-pair version when the inner loop starts at the same position as the outer one. Let them run `example-2`: it gives six pairs instead of three.
- **Returning each pair of values once.** The task counts positions, so repeats stay. Let them run `all-equal-four`: the answer has six entries, all the same.

## Prerequisites

- Arrays, and a loop with two indexes.
- What sorted order says about the values between two positions.
- Counting the pairs in a group: three things make three pairs, four make six.
