You get two strings, `s` and `t`, of the same length. In one step you can change any one letter of `t` into any other lowercase letter.

Return the fewest steps that make `t` an anagram of `s`. Two strings are anagrams when they use the same letters, each one the same number of times, in any order.

<figure data-figure="question"></figure>

If `t` is already an anagram of `s`, the answer is `0`.

## Constraints

- `1 <= s.length <= 5 * 10^4`
- `t.length == s.length`
- `s` and `t` contain only lowercase English letters.
