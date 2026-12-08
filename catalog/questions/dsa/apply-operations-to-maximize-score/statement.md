You have an array `nums` of `n` positive integers and a number `k`. Your score starts at 1.

You may perform at most `k` operations. In each operation, pick a non-empty block of consecutive elements that you have not picked before. Inside that block, find the element with the highest prime score. If several elements share the highest prime score, the winner is the leftmost of them. Then multiply the current score by the winner's value.

The prime score of a number is how many different primes divide it. For example, 12 has prime score 2, because 12 = 2 × 2 × 3 is divisible by the two distinct primes 2 and 3.

Return the largest score you can reach, modulo 10^9 + 7.

## Constraints

- `1 <= n == nums.length <= 10^5`
- `1 <= nums[i] <= 10^5`
- `1 <= k <= min(n * (n + 1) / 2, 10^9)`
