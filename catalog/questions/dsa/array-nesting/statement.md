You are given a list `nums` that holds every whole number from 0 to n - 1 exactly once, in some order.

Pick a starting position `k`. Write down `nums[k]`. Then use that number as the next position and write down the value there. Keep going this way, and stop just before a value you would write a second time. The values you wrote down form the set for `k`.

Return the size of the largest set you can get, over all starting positions.

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] < nums.length`
- Every value in `nums` is different.
