A list of integers `nums` is a run-length encoding. Read it as consecutive pairs. In each pair, the first number is a count and the second number is a value. A pair `(count, value)` stands for `count` copies of `value`.

<figure data-figure="question"></figure>

Expand every pair from left to right, writing out its copies, and join the pieces into one list. Return that list.

## Constraints

- `2 <= nums.length <= 100`
- `nums.length` is even
- `1 <= nums[i] <= 100`
