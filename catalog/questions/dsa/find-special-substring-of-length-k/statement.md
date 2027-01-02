You get a string `s` and an integer `k`.

A **block** is a stretch of identical letters in `s` that can't be made longer on either side. For example, `bbbacc` has three blocks: `bbb`, `a` and `cc`.

Return `true` if some block has exactly `k` letters. Otherwise return `false`. Part of a longer block does not count.

<figure data-figure="question"></figure>

## Constraints

- `1 <= k <= s.length <= 100`
- `s` contains only lowercase English letters.
