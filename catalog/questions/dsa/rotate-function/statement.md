You are given a list of `n` integers, `nums`. One rotation takes the last element and puts it at the front.

`F(k)` is the total of the list after `k` rotations. To work it out, multiply each element by its index, counting from 0, and add up the results.

Return the largest of `F(0)`, `F(1)`, and so on up to `F(n - 1)`. It can be negative, and it can be too big for a 32-bit integer.

The picture shows the last example before any rotation and after one.

<figure data-figure="question"></figure>

## Constraints

- `n == nums.length`
- `1 <= n <= 10^5`
- `-100 <= nums[i] <= 100`
