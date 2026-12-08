## Write the numbers out and count digits

Go through the positive integers in order and add up how many digits each one has. Once the running count reaches `n`, the position falls inside the current number, and the answer is the digit at the right place in it. This is correct and easy to check by hand. It takes one step per whole number written before position `n`, which is O(n) steps and O(1) space. The largest `n` is about 2 * 10^9 positions, which is hundreds of millions of whole numbers to walk through, so this does too much work for the largest inputs.

## Skip whole groups by digit count

The positive integers fall into groups by how many digits they have. There are 9 one-digit numbers, 90 two-digit numbers, 900 three-digit numbers, and so on. The group with `d` digits holds `9 * 10^(d - 1)` numbers, and it takes `d` times that many positions.

Skip whole groups: while `n` is past the end of the current group, subtract the group's digit count from `n` and move to the next group. At most about ten groups are needed. Then `n` is a position inside the group, counted from the group's start. Divide by the digit count to find the number, and take the remainder to find the digit inside it. This takes O(log n) time and O(1) space.

On the first example, `n = 15`:

| Step | Group | Positions left | Result |
|---|---|---|---|
| 1 | one-digit, 9 numbers, 9 positions | 15 > 9, so 15 - 9 = 6 | move on |
| 2 | two-digit, 90 numbers, 180 positions | 6 is inside | number 10 + (6 - 1) / 2 = 12, digit (6 - 1) mod 2 = 1 |

The second digit of 12 is `2`, so the answer is 2.
