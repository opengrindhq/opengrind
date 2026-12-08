You get a list of positive whole numbers. Look at every contiguous piece of the list that holds at least one number. For each piece, take the bitwise AND of all its numbers.

Find the largest AND value that any piece can produce. Then return the number of numbers in the longest piece that produces that value.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^6`
