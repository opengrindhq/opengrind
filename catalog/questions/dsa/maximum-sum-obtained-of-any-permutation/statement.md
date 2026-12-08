You have a list `nums` of `n` whole numbers, and a list `requests` of index ranges. Request `i` is `[start, end]`. It asks for the sum of the values at positions `start` through `end`, with both ends included, once the numbers are arranged.

Before the requests are read, you may put the numbers of `nums` into any order you like. Return the largest total of all the requests together, over every arrangement. The total can be very large, so return it modulo `10^9 + 7`.

## Constraints

- `1 <= n == nums.length <= 10^5`
- `0 <= nums[i] <= 10^5`
- `1 <= requests.length <= 10^5`
- `requests[i].length == 2`
- `0 <= start <= end < n`
