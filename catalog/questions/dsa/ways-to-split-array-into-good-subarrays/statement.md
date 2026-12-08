You get a list of 0s and 1s. Cut the list into one or more pieces that sit next to each other and together cover the whole list. A piece is fine when it holds exactly one `1`.

Return how many different ways there are to cut the list into fine pieces. Two ways differ when their cut positions differ. The count can be large, so return it modulo `10^9 + 7`. If no way exists, return `0`.

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] <= 1`
