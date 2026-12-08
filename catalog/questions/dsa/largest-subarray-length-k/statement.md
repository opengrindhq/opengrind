You get a row of integers `nums`, none of them repeated, and a count `k`.

Look at every run of exactly `k` numbers that sits side by side in the row. Read each run as a word, and compare two runs from their first spot onward: at the first spot where they disagree, the run with the bigger number is the bigger run.

Return the biggest run as a list, keeping its numbers in their original order.

## Constraints

- `1 <= k <= nums.length <= 10^5`
- `-10^9 <= nums[i] <= 10^9`
- All values in `nums` are distinct.
