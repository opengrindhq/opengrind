Every non-negative integer `num` has a code, made of the characters `0` and `1`.

To build the code, take `num + 1`, write it in binary, and remove the leading 1. Keep every digit after it, zeros too.

<figure data-figure="question"></figure>

Given `num`, return its code as a string. The code of `0` is the empty string.

## Constraints

- `0 <= num <= 10^9`
