## Pattern

A count of pairs inside a range of sums. Count the pairs under one limit, then take the difference of two such counts.

## Key insight

Once the numbers are sorted, the pairs with a sum at most a limit can be counted in one walk from both ends. When the two ends fit under the limit, the left end pairs with every number up to the right end.

## Questions that lead there

1. How many pairs does the brute force check for 100,000 numbers?
2. What does a sum between lower and upper mean when you compare it with the pairs below upper and the pairs below lower?
3. If you could count the pairs with a sum at most one limit quickly, how would you get the answer for the range?
4. Suppose the numbers are sorted and the two ends already sum to at most the limit. What about the numbers between them and the right end?
5. When the two ends sum to more than the limit, which end can you give up, and why?

## Traps

- **Counting only the upper bound.** Ask what happens to a pair whose sum is below lower. Let them run `lower-bound-matters`.
- **Treating upper as exclusive.** Ask whether a sum exactly equal to upper counts. Let them run `upper-bound-exact`.
- **Treating lower as exclusive.** Ask about a pair whose sum is exactly lower. Let them run `two-numbers-in`.
- **Counting in a 32-bit integer.** The all-equal test has about 5 billion pairs. Let them run `large-all-equal`.

## Prerequisites

- Sorting, and walking two indices toward each other.
- Counting pairs with a condition, and taking the difference of two counts.
