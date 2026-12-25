You are given a list `nums` that holds every whole number from 0 to `n - 1` exactly once, in some order. Here `n` is the length of the list.

Pick a starting position `k` and write down `nums[k]`. Use that value as the next position, and write down the value there. Keep going, and stop just before you would write a value a second time. The values you wrote down form the set for `k`.

Return the size of the largest set, over all starting positions.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] < nums.length`
- Every value in `nums` is different.
