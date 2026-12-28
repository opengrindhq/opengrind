You get a positive integer `n`. Find every way to write it as a sum of positive integers. Each way is called a partition of `n`, and the numbers in it are its parts.

A partition may use the same part more than once. Two sums with the same parts are the same partition, whatever their order: 1 + 1 + 2 and 2 + 1 + 1 count once. The number `n` on its own is a partition too.

<figure data-figure="question"></figure>

Return every partition once, as a list of its parts. Inside a list, the parts go from small to large, and equal parts may repeat. The lists themselves may come in any order.

## Constraints

- `1 <= n <= 18`
