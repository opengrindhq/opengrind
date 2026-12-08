You get a list `nums` of positive whole numbers. Count the pairs of lists `(first, second)` that meet all of these conditions:

- Both lists have the same length as `nums`, and every value in them is a whole number that is 0 or more.
- `first` never goes down: each value is at least the value before it.
- `second` never goes up: each value is at most the value before it.
- At every position `i`, `first[i] + second[i]` equals `nums[i]`.

Return the number of such pairs, taken modulo `10^9 + 7`.

## Constraints

- `1 <= nums.length <= 2000`
- `1 <= nums[i] <= 50`
