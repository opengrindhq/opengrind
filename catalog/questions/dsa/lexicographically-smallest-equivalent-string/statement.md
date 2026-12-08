You have two strings `s1` and `s2` of the same length, and a string `base_str`. Each position pairs the letter from `s1` with the letter at the same position in `s2`, and those two letters count as equivalent. Equivalence is reflexive, symmetric and transitive, so letters linked through a chain of pairs are all equivalent to each other.

You may replace any letter of `base_str` with any letter equivalent to it. Return the lexicographically smallest string you can make this way.

## Constraints

- `1 <= s1.length, s2.length, base_str.length <= 1000`
- `s1.length == s2.length`
- `s1`, `s2`, and `base_str` consist of lowercase English letters.
