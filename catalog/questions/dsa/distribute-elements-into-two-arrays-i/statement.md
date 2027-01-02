Split the integers in `nums` between two lists, `first` and `second`. Take the numbers in order, one at a time.

- `nums[0]` goes into `first`, and `nums[1]` goes into `second`.
- From the third number on, compare the last element of `first` with the last element of `second`. If the last element of `first` is larger, add the number to the end of `first`. Otherwise, add it to the end of `second`.

Return one list: all of `first`, followed by all of `second`.

<figure data-figure="question"></figure>

## Constraints

- `3 <= nums.length <= 50`
- `1 <= nums[i] <= 100`
- Every value in `nums` is different, so the two last elements are never equal.
