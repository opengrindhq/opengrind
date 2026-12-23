You are given a list of integers, `nums`, that never changes. You will be asked for the sum of many ranges of it.

Write a class `NumArray`:

- `NumArray(nums)` takes the list and returns nothing. You may prepare anything you like here.
- `sum_range(left, right)` returns the sum of the numbers from index `left` to index `right`, both included.

Numbers can be negative and can repeat. When `left` and `right` are the same, the answer is that one number. There can be thousands of calls on the same list, so each one should be fast.

A test's first call makes the `NumArray`. Then it calls `sum_range` in order and checks what each call returns. The picture below shows the list and the calls of the first example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 10^4`
- `-10^5 <= nums[i] <= 10^5`
- `0 <= left <= right < nums.length`
- At most `10^4` calls are made to `sum_range`.
