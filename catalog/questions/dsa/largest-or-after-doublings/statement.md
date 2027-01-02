You are given a list of integers, `nums`, and an integer `k`. Values may repeat.

In one operation you pick any number in the list and double it. You may do at most `k` operations in total. You choose the number each time, and you may pick the same one again.

Then take the bitwise OR of all the numbers. The OR of a list has a 1 in each binary place where at least one number has a 1. Most languages write it `a | b`.

<figure data-figure="question"></figure>

Return the largest OR you can reach. Return only that value, not which numbers you doubled. It may not fit in 32 bits.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
- `1 <= k <= 15`
