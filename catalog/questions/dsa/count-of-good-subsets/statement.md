You get an array `nums` of positive integers. A subset is any choice of positions in the array, including none of them. Two subsets are different when they pick different positions, even if the values are equal.

Multiply the values a subset picks. The subset is good when that product is a prime, or a product of primes that are all different. So 6 = 2 × 3 is good, and 4 = 2 × 2 is not. A product of 1 is not good either, and picking nothing gives 1.

Return how many good subsets there are, modulo `1000000007`. If there are none, return 0.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 30`
