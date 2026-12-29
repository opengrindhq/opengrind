You have an array `nums` of positive integers. Make every number equal to the same palindrome.

A palindrome is a positive integer that reads the same backwards, such as 7, 77 or 818. You choose which one, but it must be less than 10^9.

You may change any number to any other positive integer. Changing `a` to `b` costs `|a - b|`, the distance between them. A number that already equals the palindrome costs nothing.

<figure data-figure="question"></figure>

Return the least total cost.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
- Values can repeat, and `nums` is in no particular order.
- The total can be larger than a 32-bit integer holds.
