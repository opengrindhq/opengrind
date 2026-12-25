You are given two strings `s1` and `s2` of the same length, and a third string `base_str`. At each position, the letter in `s1` and the letter in `s2` form a pair, and the two are equivalent. Equivalence works both ways and carries on through a chain: if `a` is equivalent to `b`, and `b` to `c`, then `a` is equivalent to `c`.

You may replace any letter of `base_str` with a letter equivalent to it, as often as you like. A letter in no pair can't change. Return the lexicographically smallest string you can make, the one that comes first in dictionary order.

<figure data-figure="question"></figure>

`base_str` may have a different length from `s1` and `s2`. A pair may repeat, and it may hold the same letter twice.

## Constraints

- `1 <= s1.length, s2.length, base_str.length <= 1000`
- `s1.length == s2.length`
- `s1`, `s2` and `base_str` hold only lowercase English letters.
