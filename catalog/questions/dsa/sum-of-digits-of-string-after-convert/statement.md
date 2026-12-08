You get a string of lowercase letters and a number `k`. Turn the string into a number, then shrink that number down to the total of its digits. Do this shrinking `k` times in total.

To build that number, swap each letter for its place in the alphabet: `a` becomes 1, `b` becomes 2, and so on up to `z`, which becomes 26. Write those values one after another, so that each letter's value keeps its own digits.

Return what remains after the `k` rounds of adding up digits.

## Constraints

- `1 <= s.length <= 100`
- `1 <= k <= 10`
- `s` contains only lowercase English letters.
