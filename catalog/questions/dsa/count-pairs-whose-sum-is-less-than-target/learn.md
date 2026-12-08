## Pattern

Two pointers from opposite ends of a sorted array, where one step settles a whole group of pairs.

## Key insight

After sorting, if the left number and the right number sum to less than the target, then the left number also sums to less than the target with every number between them. So one successful check counts a whole range of pairs.

## Questions that lead there

1. How many pairs does an array of n numbers have, and how long does checking each one take?
2. What changes if the numbers are in order?
3. Take the smallest number and the largest number. If their sum is too big, which one can you drop?
4. If the smallest and largest sum to less than the target, how many other positions pair with the smallest and also count?
5. What should the count go up by in that step?

## Traps

- **Using at most the target.** Ask whether a pair that sums to exactly the target should count. Let them run `duplicates-trap`.
- **Counting one per step.** Ask how many pairs one successful step covers. Let them run `one-step-trap`.

## Prerequisites

- Sorting a list.
- Moving two indexes toward each other.
