Given a list of positive whole numbers, decide whether some three of them can be the sides of a right triangle.

Pick three different positions in the list and call their values `x`, `y` and `z`, in any order you like. They form a triple when `x` squared plus `y` squared equals `z` squared.

<figure data-figure="question"></figure>

The list is in no particular order, so `z` may come before `x` and `y`. A value may repeat, and each position can be used once.

Return true if at least one triple exists, and false otherwise.

## Constraints

- `3 <= n <= 1000`, where `n` is the length of the list
- `1 <= nums[i] <= 10^4`
