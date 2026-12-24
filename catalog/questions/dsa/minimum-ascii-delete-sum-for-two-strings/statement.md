You are given two strings, `s1` and `s2`. Delete letters from either one, or from both, until the two are equal. The letters left stay in their order.

Deleting a letter costs its character code: `a` costs 97, `b` costs 98, and so on up to `z`, which costs 122. Return the smallest total cost.

<figure data-figure="question"></figure>

You may delete every letter of a string, and two empty strings are equal. If the strings are equal already, the cost is `0`.

## Constraints

- `1 <= s1.length, s2.length <= 1000`
- `s1` and `s2` contain only lowercase English letters, and a letter may repeat.
