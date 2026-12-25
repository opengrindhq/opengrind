You are given two strings, `s1` and `s2`, of the same length. Both hold the same letters, possibly in a different order. A letter may appear more than once.

A swap picks any two positions in `s1` and exchanges the letters there. Return the fewest swaps that turn `s1` into `s2`. If the strings are already equal, return 0.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s1.length <= 20`
- `s2.length == s1.length`
- `s1` and `s2` contain only the letters `a` to `f`.
- `s2` is an anagram of `s1`: the same letters, each the same number of times.
