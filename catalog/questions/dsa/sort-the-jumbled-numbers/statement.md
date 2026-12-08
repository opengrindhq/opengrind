A shuffled decimal system relabels the digits 0 to 9. `mapping[d]` is the new digit for digit `d`, and all ten entries are different.

To find the value of a number, replace each of its digits with the new digit. Any leading zeros that result are dropped, so the value is an ordinary whole number. For example, if digit 4 becomes 7 and digit 2 becomes 0, then 42 becomes 70.

Given `nums`, return the numbers sorted by their new values, smallest first. Numbers with equal new values keep the order they had in `nums`. Return the original numbers, not their new values.

## Constraints

- `mapping.length == 10`
- `0 <= mapping[i] <= 9`, and all values of `mapping[i]` are unique.
- `1 <= nums.length <= 3 * 10^4`
- `0 <= nums[i] < 10^9`
