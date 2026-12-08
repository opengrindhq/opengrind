Methods are numbered from `0` to `n - 1`. Each pair `[a, b]` in `invocations` means method `a` calls method `b`. No pair is listed twice, and no method calls itself.

Method `k` has a known bug. Method `k` and every method it calls, directly or through other calls, are suspicious. You want to cut all suspicious methods out. That is allowed only when every call into the suspicious group comes from inside it.

Return the methods that remain, in any order. If the suspicious methods cannot all be cut out under that rule, cut none and return every method.

## Constraints

- `1 <= n <= 10^5`
- `0 <= k <= n - 1`
- `0 <= invocations.length <= 2 * 10^5`
- `invocations[i]` is `[a, b]` with `0 <= a, b <= n - 1` and `a != b`
- No pair appears twice in `invocations`.
