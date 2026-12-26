You are given a list of positive integers `nums` and a cap `threshold`. A stretch is a block of one or more neighbouring numbers that meets three rules:

- Its first number is even.
- Each pair of neighbours in it has one even and one odd number.
- Every number in it is at most `threshold`.

<figure data-figure="question"></figure>

Return the length of the longest stretch. Return `0` if there is none.

A single even number at most `threshold` is a stretch of length 1.

## Constraints

- `1 <= nums.length <= 100`
- `1 <= nums[i] <= 100`
- `1 <= threshold <= 100`
