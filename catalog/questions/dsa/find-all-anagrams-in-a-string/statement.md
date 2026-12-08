You get two strings of lowercase letters, `s` and `p`. A string is an anagram of `p` when it uses exactly the same letters as `p`, with the same count of each letter, in any order.

Find every starting index in `s` where the stretch of `s` that is `len(p)` letters long is an anagram of `p`. Return the starting indices in any order. If no stretch matches, or `p` is longer than `s` so there is no such stretch, return an empty list.

## Constraints

- `1 <= s.length, p.length <= 3 * 10^4`
- `s` and `p` consist of lowercase English letters.
