You are given a list `nums` of distinct positive integers. Take the numbers at four different positions and arrange them as a tuple `(a, b, c, d)`. The tuple is good when `a × b = c × d`.

<figure data-figure="question"></figure>

The same four numbers in another order make a different tuple. Return the number of good tuples, or 0 if there are none.

## Constraints

- `1 <= nums.length <= 1000`
- `1 <= nums[i] <= 10^4`
- All values in `nums` are distinct.
