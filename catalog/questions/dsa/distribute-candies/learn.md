## Pattern

Count distinct values, then apply a limit that comes from the size of the input.

## Key insight

How many candies of each type there are does not matter. Only the number of different types counts. The child can taste at most half the candies, so she can taste at most that many types, and at most the number of types in the bag.

## Questions that lead there

1. Does it matter how many candies of one type the child eats?
2. What is the most she can eat, and does that always leave room for every type?
3. Which of the two limits is the one that binds in a bag with only three types and many candies?
4. How do you count the different values in a list without looking at any of them twice?

## Traps

- **Forgetting the half-the-candies limit.** Ask how many candies she can eat in a bag of six. Let them run `cap-at-half`.
- **Taking one candy fewer than half.** Ask whether she is allowed to eat exactly half. Let them run `two-candies-different`.
- **Treating a type with many copies as several types.** Ask how many types a bag of ten 9s holds. Let them run `all-equal`.

## Prerequisites

- Using a hash set to count distinct values.
- Integer division and taking the smaller of two numbers.
