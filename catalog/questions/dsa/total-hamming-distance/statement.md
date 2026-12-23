Write two integers in binary, with zeros added in front so both have the same length. Their Hamming distance is the number of places where their digits differ.

You get a list `nums` of integers, none of them negative. Return the sum of the Hamming distances over every pair of positions `i < j`.

Values can repeat. Two equal numbers at different positions are still a pair, and their distance is 0. A list of one number has no pairs, so return 0.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 10^4`
- `0 <= nums[i] <= 10^9`
- The answer fits in a signed 32-bit integer.
