You are given a list `nums` of N positive integers. Build a number `X` from it: take the first N primes (2, 3, 5, ...), raise the first prime to the power `nums[0]`, the second to the power `nums[1]`, and so on, then multiply them all.

<figure data-figure="question"></figure>

Count the sequences of integers greater than 1 whose product is `X`. Order matters: 2, 6 and 6, 2 are two different sequences. A sequence may have any length, and `X` alone is a sequence of length one.

Return the count modulo 1000000007.

## Constraints

- `2 <= nums.length <= 500`
- `1 <= nums[i] <= 99`
- The sum of `nums` is at most 400.
