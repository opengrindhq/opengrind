Given an array of integers `nums`, find every triplet of values `a`, `b`, `c` from the array with `a² + b² = c²`.

Pick three different positions in the array and read their values. Each triplet is written `[a, b, c]` with `a < b < c`. Because the values are positive, `c` is the largest of the three. A triplet of values is listed once, even if the array holds several copies of those values.

Return all triplets sorted by `c`, and then by `a`. If there are none, return an empty list.

## Constraints

- `1 <= nums.length <= 2000`
- `1 <= nums[i] <= 10000`
