Sort a list of numbers and look at each neighbouring pair in the sorted order. The imbalance of the list is how many of those pairs are more than 1 apart. Equal neighbours do not count, and neighbours exactly 1 apart do not count either.

Given `nums`, find the imbalance of every unbroken, non-empty stretch of consecutive entries, and return the total of those imbalances.

## Constraints

- `1 <= nums.length <= 1000`
- `1 <= nums[i] <= nums.length`
