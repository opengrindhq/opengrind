You get a string `s`, a group size `k`, and a fill letter. Cut `s` from front to back into groups of exactly `k` letters. If the last piece has fewer than `k` letters, add copies of the fill letter to its end until it has `k`. If the string divides evenly, no fill letter is added.

Return the groups in order, as a list of strings. Joining the groups and then removing the fill letters that were added should give back `s`.

## Constraints

- `1 <= s.length <= 100`
- `1 <= k <= 100`
- `s` consists of lowercase English letters only.
- `fill` is a lowercase English letter.
