You are given `digits`, a string of digits from 2 to 9. On an old phone, each of these keys carries a few letters:

- 2: a, b, c
- 3: d, e, f
- 4: g, h, i
- 5: j, k, l
- 6: m, n, o
- 7: p, q, r, s
- 8: t, u, v
- 9: w, x, y, z

Return every word you can spell by choosing one letter for each digit, in the order the digits come. A word is any such string of letters; it need not be a real word. Return the words in any order.

If `digits` is empty, return an empty list.

<figure data-figure="question"></figure>

## Constraints

- `digits` has between 0 and 4 digits, and a digit may repeat.
- Each digit is between 2 and 9, inclusive.
