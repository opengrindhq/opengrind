Take a list of integers, `nums`, and rearrange its values into the next arrangement.

The next arrangement is the smallest arrangement that is larger than the current one. Compare two arrangements from left to right, the way words are ordered in a dictionary: the first place where they differ decides.

If the list is already the largest arrangement, change it into the smallest one, with the values sorted from smallest to largest (equal values sit side by side).

Change the list in place. Do not return a new list. Use only a fixed amount of extra memory.

## Constraints

- `1 <= nums.length <= 100`
- `0 <= nums[i] <= 100`
