You get a list of integers, `nums`, in ascending order, and three integers `a`, `b` and `c`. The numbers in `nums` can be negative, and they can repeat.

Apply `f(x) = a * x * x + b * x + c` to every number in `nums`. Return all the results in ascending order. If two results are equal, keep both.

<figure data-figure="question"></figure>

Aim for O(n) time.

## Constraints

- `1 <= nums.length <= 200`
- `-100 <= nums[i], a, b, c <= 100`
- `nums` is sorted in ascending order.
