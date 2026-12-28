You get a list of positive integers `nums`. Pick any group of its elements and combine them with bitwise OR. The result is a number the group makes.

Bitwise OR works on numbers in binary. The result has a 1 in each binary place where at least one number in the group has a 1. So 12 OR 1 OR 4 is 13.

A group needs at least one element. An element on its own is a group and makes its own value. The elements don't have to be next to each other. Values can repeat.

Return the smallest positive integer that no group makes. It can be larger than every element.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
