You are given two strings, `s` and `p`. An anagram of `p` has the same letters as `p`, each as many times, in any order. `p` is an anagram of itself.

A stretch of `s` is a run of letters next to each other. Return every index of `s` where a stretch that is an anagram of `p` starts. The indices may be in any order.

<figure data-figure="question"></figure>

Letters may repeat, and matching stretches may overlap. If no stretch matches, return an empty list. `p` may be longer than `s`; then the list is empty too.

## Constraints

- `1 <= s.length, p.length <= 3 * 10^4`
- `s` and `p` consist only of lowercase English letters.
