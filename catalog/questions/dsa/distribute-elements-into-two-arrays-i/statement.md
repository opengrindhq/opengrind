Build two lists, `first` and `second`, from the numbers in `nums`. Take the numbers in order, one at a time.

The first number goes into `first`, and the second number goes into `second`. From the third number on, compare the last element of `first` with the last element of `second`. If `first`'s last element is larger, the number goes onto `first`. Otherwise it goes onto `second`. (Values are distinct, so the two last elements are never equal.)

Return `first` followed by `second` as one list.

## Constraints

- `3 <= nums.length <= 50`
- `1 <= nums[i] <= 100`
- Every value in `nums` is different.
