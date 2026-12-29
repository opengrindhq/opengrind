You get a list of positive integers, `nums`. Two numbers are coprime when their greatest common divisor is 1.

While two neighbours are not coprime, take such a pair and replace both numbers with one: their least common multiple. Stop when every pair of neighbours is coprime.

Return the final list, in order. It comes out the same whichever pair you merge first.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^5`
- Every value in the final list is at most `10^8`.
