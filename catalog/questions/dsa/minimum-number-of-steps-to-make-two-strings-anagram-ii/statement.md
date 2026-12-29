You get two strings, `s` and `t`. In one step you can append any one lowercase letter to the end of `s` or to the end of `t`.

Return the fewest steps that make `s` and `t` anagrams of each other. Two strings are anagrams when they use the same letters, each one the same number of times, in any order.

<figure data-figure="question"></figure>

The strings may start with different lengths. If they are already anagrams, the answer is `0`.

## Constraints

- `1 <= s.length, t.length <= 2 * 10^5`
- `s` and `t` contain only lowercase English letters.
