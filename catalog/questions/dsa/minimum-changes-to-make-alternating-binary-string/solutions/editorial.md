## Count the mismatches with one pattern

An alternating string is one of two patterns: 0 1 0 1 and so on, or 1 0 1 0 and so on. Whichever pattern we choose, each position has one target character.

Take the pattern that starts with 0. Count the positions where `s` differs from it. Call that count `m`. The other pattern is the exact opposite, so it differs at every position where the first pattern agrees, and agrees where the first pattern differs. Its count is therefore the length minus `m`.

The answer is the smaller of `m` and the length minus `m`. One pass over the string gives both. The time is O(n) and the space is O(1).

Walkthrough on `0110`, with length 4:

| Position | s | 0 1 0 1 target | Mismatch |
|---|---|---|---|
| 0 | 0 | 0 | no |
| 1 | 1 | 1 | no |
| 2 | 1 | 0 | yes |
| 3 | 0 | 1 | yes |

So `m` is 2. The other pattern gives 4 minus 2, which is also 2. The answer is 2.
