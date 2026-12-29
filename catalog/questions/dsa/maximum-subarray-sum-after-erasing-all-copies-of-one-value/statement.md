You get an array `nums` of integers. Values may repeat.

You may choose one value and delete every copy of it, or delete nothing. The elements left close up and keep their order. You may not delete a value if that would leave the array empty.

A block is one or more elements in a row. Return the largest sum of a block, over every array you could end up with.

A block can't be empty, so the answer can be negative. It may not fit in 32 bits.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 10^5`
- `-10^6 <= nums[i] <= 10^6`
