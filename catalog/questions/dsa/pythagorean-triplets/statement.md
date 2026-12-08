Given a list of positive whole numbers, decide whether some three of them can be the sides of a right triangle.

Pick three different positions in the list and call their values `x`, `y` and `z`. They form a triple when `x` squared plus `y` squared equals `z` squared.

The three picks can come in any order in the list. A value may repeat, but two picks can only share a value if that value appears at two positions.

Return true if some such triple exists, and false otherwise.

## Constraints

- `3 <= n <= 1000`, where n is the length of the list
- `1 <= nums[i] <= 10^4`
