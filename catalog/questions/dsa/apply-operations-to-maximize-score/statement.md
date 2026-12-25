You have an array `nums` of positive integers and a number `k`. Your score starts at 1.

You may perform at most `k` operations. In each one, pick a block, a run of one or more neighbouring numbers, that you have not picked before. The number in the block with the highest prime score wins it. If several tie, the leftmost of them wins. Your score is then multiplied by the winner.

The prime score of a number is how many different primes divide it. For example, 12 = 2 × 2 × 3 has prime score 2, for the primes 2 and 3. The prime score of 1 is 0.

Return the largest score you can reach, modulo 10^9 + 7.

<figure data-figure="question"></figure>

Blocks are told apart by position, so two blocks with the same numbers in different places both count.

## Constraints

- `1 <= n == nums.length <= 10^5`
- `1 <= nums[i] <= 10^5`
- `1 <= k <= min(n * (n + 1) / 2, 10^9)`
