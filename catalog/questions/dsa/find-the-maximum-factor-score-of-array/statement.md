The factor score of a list is its greatest common divisor (GCD) multiplied by its least common multiple (LCM). The GCD is the largest integer that divides every number in the list. The LCM is the smallest positive integer that every number in the list divides.

A list with one number scores that number squared. An empty list scores 0.

You are given a list of positive integers, `nums`. Values may repeat. You may drop one number, or drop none.

<figure data-figure="question"></figure>

Return the highest factor score you can reach. It can be larger than a 32-bit integer.

## Constraints

- `1 <= nums.length <= 100`
- `1 <= nums[i] <= 30`
