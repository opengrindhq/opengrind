You have a list `nums` of positive integers. Values can repeat.

One operation picks a number and replaces it with exactly half of its value. Nothing is rounded: a 9 becomes 4.5. You may pick the same number again later and halve what is left of it.

The picture below shows the numbers of the first example.

<figure data-figure="question"></figure>

Return the fewest operations that make the sum of the list drop by at least half of its starting sum. A drop of exactly half is enough.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^7`
