A collection holds copies of IDs. It starts empty and changes one step at a time.

You are given two integer arrays of the same length, `nums` and `freq`. Step `i` changes the number of copies of ID `nums[i]`:

- If `freq[i]` is positive, `freq[i]` copies are added.
- If `freq[i]` is negative, `-freq[i]` copies are removed. There are always enough copies to remove.

After each step, report how many copies the most common ID has. If the collection is empty, report 0.

<figure data-figure="question"></figure>

Return the reports in order, one for each step.

## Constraints

- `1 <= nums.length == freq.length <= 10^5`
- `1 <= nums[i] <= 10^5`
- `-10^5 <= freq[i] <= 10^5`
- `freq[i]` is never 0
- No ID ever has a negative count
