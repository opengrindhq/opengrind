You are given a list of integers, `nums`, that forms a ring: the last number is next to the first. The numbers can be negative, zero or positive, and values can repeat.

A run is one or more neighbouring numbers in the ring. It may go past the last number and carry on at the first. It may hold the whole ring, but it uses each place at most once. Its total is the sum of its numbers.

<figure data-figure="question"></figure>

Return the largest total any run has. When every number is negative, the answer is negative too.

## Constraints

- `1 <= nums.length <= 3 * 10^4`
- `-3 * 10^4 <= nums[i] <= 3 * 10^4`
