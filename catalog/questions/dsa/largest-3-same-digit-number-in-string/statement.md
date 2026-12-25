You are given a string `num` made of digits. A block is three characters that sit side by side in it.

A block is good when all three of its characters are the same digit. A block can sit inside a longer run: in `4444`, the first three 4s form a good block, and so do the last three.

<figure data-figure="question"></figure>

Return the largest good block as text, exactly as it appears. Larger means larger as a number, so `999` beats `888`. The block `000` is good too, and it is the smallest one. If the string has no good block, return an empty string `""`.

## Constraints

- `3 <= num.length <= 10^3`
- `num` consists of digits only.
