The digits 0 to 9 have been swapped around. `mapping[d]` is the new digit for digit `d`, and all ten entries are different.

To find the new value of a number, replace each of its digits with the new digit. Any leading zeros that result are dropped, so the new value is an ordinary whole number. For example, if 4 becomes 7 and 2 becomes 0, then 42 becomes 70, and 24 becomes 07, which is 7. The number 0 is a single digit, and it is replaced like any other.

<figure data-figure="question"></figure>

Given `nums`, return the numbers sorted by their new values, smallest first. Numbers with equal new values keep the order they had in `nums`. Return the original numbers, not their new values.

## Constraints

- `mapping.length == 10`
- `0 <= mapping[i] <= 9`, and all values of `mapping[i]` are unique.
- `1 <= nums.length <= 3 * 10^4`
- `0 <= nums[i] < 10^9`
