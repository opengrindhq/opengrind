The score of a list is the total of the absolute gaps between each entry and the entry after it. You may choose one contiguous stretch of the list and reverse it, exactly once. The stretch can be the whole list or a single entry, and reversing a single entry changes nothing.

Return the highest score the list can reach after that one reversal.

## Constraints

- `2 <= nums.length <= 3 * 10^4`
- `-10^5 <= nums[i] <= 10^5`
