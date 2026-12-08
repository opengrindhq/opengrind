You get a string `s` made only of the digits `0` to `4`, and an integer `k`.

Take a substring `t` of `s` whose length is at least `k`. For each digit, count how often it appears in `t`. A digit that does not appear in `t` has count 0, which is even.

Pick two different digits `a` and `b` so that the count of `a` in `t` is odd and the count of `b` in `t` is even. The value of that pick is the count of `a` minus the count of `b`.

Return the largest value over all substrings `t` and all valid picks. The input always has at least one valid pick.

## Constraints

- `3 <= s.length <= 3 * 10^4`
- `s` consists only of the digits `0` to `4`
- `1 <= k <= s.length`
