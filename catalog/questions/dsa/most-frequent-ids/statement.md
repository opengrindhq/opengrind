You have two arrays, `nums` and `freq`, of the same length. Step `i` changes the collection of IDs: `nums[i]` is the ID, and `freq[i]` is how many copies to change.

- If `freq[i]` is positive, that many copies of ID `nums[i]` are added.
- If `freq[i]` is negative, that many copies of ID `nums[i]` are removed.

After each step, report how many copies the most common ID has. If the collection is empty after a step, report 0 for that step.

Return the list of reports, one per step, in order.

## Constraints

- `1 <= nums.length == freq.length <= 10^5`
- `1 <= nums[i] <= 10^5`
- `-10^5 <= freq[i] <= 10^5`
- `freq[i]` is never 0
- No ID ever has a negative count
