You get an array `nums` of integers. A subset is any selection of elements, where elements are told apart by their position, so two subsets are different when they pick different positions. The empty selection is a subset too.

A subset is good when the product of its values can be written as a product of one or more different primes. The product of a subset counts a repeated value once for each time it appears in the subset. So the empty product 1 is not good, and a product with a repeated prime, such as 4, is not good.

Return how many good subsets there are, modulo `1000000007`.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 30`
