You get two integers `n` and `start`. They describe an array `nums` of length `n`, where `nums[i] = start + 2 * i` for each index `i`, counting from 0.

<figure data-figure="question"></figure>

Return the bitwise XOR of every value in `nums`. XOR compares two numbers in binary, digit by digit. It gives a 1 where the digits differ and a 0 where they match.

When `n` is 1, the answer is the only value, `start`.

## Constraints

- `1 <= n <= 1000`
- `0 <= start <= 1000`
