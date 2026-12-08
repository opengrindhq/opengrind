Given a 0-indexed array `nums` holding `n` non-negative integers, take any index `i`. Look at the runs of consecutive elements that begin at `i`. Find the largest OR value such a run can reach, then the shortest run that reaches it.

A run's value is the bitwise OR of its elements, and every run holds at least one element.

Return an array `answer` of length `n`. `answer[i]` is the number of elements in the shortest run for index `i`.

## Constraints

- `1 <= n == nums.length <= 10^5`
- `0 <= nums[i] <= 10^9`
