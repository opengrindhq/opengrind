You are given a string `num` made of digits. Look at every block of three characters that sit side by side in it.

A block is good when all three of its characters are the same digit. A block can sit inside a longer run: in `4444`, the first three 4s form a good block, and so do the last three.

Return the largest good block as text. Compare blocks by their digits, so `999` beats `888`. If the string has no good block, return an empty string. Leading zeros count, so `000` is a good block.

## Constraints

- `3 <= num.length <= 10^3`
- `num` consists of digits only.
