You are given `strings`, a list of distinct binary strings, all of the same length. Position `c` of a string is the character at index `c`.

Choose a set of positions to check. The set tells two strings apart when they differ in at least one of its positions. The set works when it tells every pair of strings apart.

The picture shows the first example, with the strings named A, B and C.

<figure data-figure="question"></figure>

Return the smallest number of positions in a set that works. Return only the count, not the positions. All the strings are distinct, so checking every position always works.

## Constraints

- `3 <= strings.length <= 10`
- `2 <= strings[i].length <= 100`
- every string has only the characters `0` and `1`
- all strings are distinct, and all have the same length
