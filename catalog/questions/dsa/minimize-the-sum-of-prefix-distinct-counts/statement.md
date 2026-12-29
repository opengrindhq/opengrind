You are given an array of integers `nums`. Values may repeat. You may put its elements in any order.

At each position of the new order, count the distinct values from the first element up to and including that position. This is the position's prefix count. The first one is always 1.

The total is the sum of all the prefix counts. Return the smallest total any order can have.

The picture shows the first example in the order it is given, with the prefix count under each element.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 10^5`
- `-10^9 <= nums[i] <= 10^9`
