You get a string `s` made only of the digits `0` to `4`, and an integer `k`.

Take a piece of `s`: any run of neighbouring digits whose length is at least `k`. Count how often each of the five digits appears in it. A digit that does not appear has count 0, which is even.

Then pick two different digits: `a`, whose count is odd, and `b`, whose count is even. The gap is the count of `a` minus the count of `b`.

<figure data-figure="question"></figure>

Return the largest gap over all pieces and all such picks. It can be negative. The input always allows at least one pick.

## Constraints

- `3 <= s.length <= 3 * 10^4`
- `s` consists only of the digits `0` to `4`
- `1 <= k <= s.length`
