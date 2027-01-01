You are given a list `nums` of positive integers.

Two numbers are almost equal when they are equal already, or when a single swap in one of them turns it into the other. A swap picks two digit positions of a number and exchanges the digits there. The result may begin with zeros and is read as a plain number, so the digits `03` count as 3.

<figure data-figure="question"></figure>

Return how many pairs of indices `i < j` have `nums[i]` and `nums[j]` almost equal.

## Constraints

- `2 <= nums.length <= 100`
- `1 <= nums[i] <= 10^6`
