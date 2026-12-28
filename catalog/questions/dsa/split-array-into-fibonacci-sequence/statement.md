You are given a string `num` made only of digits. Cut it into pieces, in order, and read each piece as a number. The numbers must form a chain:

- There are at least three numbers.
- Every number from the third onward is the sum of the two numbers just before it.
- Every number is below `2^31`.
- No piece has a leading zero, so `05` is not allowed. The piece `0` on its own is allowed.

Every digit must belong to one of the pieces.

Return the numbers of the chain as a list, in order. If more than one chain works, return any of them. If none works, return an empty list.

<figure data-figure="question"></figure>

## Constraints

- `1 <= num.length <= 200`
- `num` contains only the digits `0` to `9`.
