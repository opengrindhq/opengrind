A stream of numbers arrives one at a time. Given the numbers `nums` in arrival order and a value `k`, report after each number the `k` numbers that have appeared most often so far.

Rank the numbers by how many times each has appeared so far, most first. Ties go to the smaller number. If fewer than `k` different numbers have appeared, the answer lists them all.

Return one entry for each number: entry `i` is the ranked list after the first `i + 1` numbers arrived.

## Constraints

- `1 <= nums.length <= 100000`
- `-10^9 <= nums[i] <= 10^9`
- `1 <= k <= 10`
