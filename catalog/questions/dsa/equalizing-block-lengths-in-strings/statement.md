You are given a string `s` of the letters `a` and `b`. A **block** is a whole stretch of the same letter, so neighbouring blocks hold different letters. For example, `abbbaa` has the blocks `a`, `bbb` and `aa`.

<figure data-figure="question"></figure>

You may add letters at the front or back of any block. Each added letter must match that block's letter. You can't remove letters.

Return the fewest letters to add so that every block has the same length. If all the blocks already have the same length, return 0.

## Constraints

- `1 <= s.length <= 10^5`
- `s` contains only the letters `a` and `b`
- The answer fits in a 32-bit integer
