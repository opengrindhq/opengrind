A project has `n` methods, numbered from `0` to `n - 1`. Each pair `[a, b]` in `invocations` means that method `a` calls method `b`.

Method `k` has a known bug. Method `k` and every method it calls, directly or through other calls, are suspicious.

<figure data-figure="question"></figure>

You want to cut all the suspicious methods. That is allowed only if no other method calls any of them.

Return the methods that remain, in any order. If the cut is not allowed, cut nothing and return every method. If every method is suspicious, the answer is an empty list.

## Constraints

- `1 <= n <= 10^5`
- `0 <= k <= n - 1`
- `0 <= invocations.length <= 2 * 10^5`
- `invocations[i]` is `[a, b]` with `0 <= a, b <= n - 1` and `a != b`
- No pair appears twice in `invocations`.
