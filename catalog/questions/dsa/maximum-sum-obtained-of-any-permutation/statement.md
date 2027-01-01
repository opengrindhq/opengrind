You have a list `nums` of `n` whole numbers, and a list `requests` of ranges of positions. Each request is a pair `[start, end]`. Its sum is the sum of the values at positions `start` through `end`, with both ends included. Positions are counted from 0.

You may first put the numbers of `nums` in any order you like. The same order is used for every request.

Find the largest total that all the request sums can add up to. The total can be very large, so return it modulo `10^9 + 7`.

A number may appear more than once in `nums`, and so may a request in `requests`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n == nums.length <= 10^5`
- `0 <= nums[i] <= 10^5`
- `1 <= requests.length <= 10^5`
- `requests[i].length == 2`
- `0 <= start <= end < n`
