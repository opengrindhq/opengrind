You get a string `s` and a removal budget `k`. Remove at most `k` characters from `s`, keeping the rest in their original order. Return `true` if the rest can read the same forwards and backwards, and `false` otherwise.

Removing zero characters is allowed, so a string that already reads the same both ways is fine.

## Constraints

- `1 <= len(s) <= 1000`
- `s` has only lowercase English letters.
- `1 <= k <= len(s)`
