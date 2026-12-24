You are given a list of integers `nums`. Numbers in it can change, and between changes you are asked for sums. Handle both kinds of request, mixed in any order.

Implement the class `NumArray`:

- `NumArray(nums)` stores the list.
- `update(index, val)` replaces the number at `index` with `val`. It returns nothing.
- `sum_range(left, right)` returns the sum of the numbers from index `left` to index `right`, both included.

Indices start at 0. Every sum uses the numbers as they are at that moment, after all the updates before it.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 3 * 10^4`
- `-100 <= nums[i] <= 100`
- `0 <= index < nums.length`
- `-100 <= val <= 100`
- `0 <= left <= right < nums.length`
- At most `3 * 10^4` calls in all are made to `update` and `sum_range`.
