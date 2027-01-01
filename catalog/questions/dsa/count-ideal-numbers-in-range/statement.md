An integer is **ideal** if you can build it by multiplying only 3s and 5s: a power of 3 times a power of 5. Either power can be zero, so 1, 9 and 25 are ideal too.

You get two integers `low` and `high`. Count the ideal numbers from `low` to `high`, including both ends.

<figure data-figure="question"></figure>

Return the count. It is 0 when the range holds no ideal number.

## Constraints

- `1 <= low <= high <= 10^9`
