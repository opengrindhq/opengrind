## Find and remove

Take each letter of the note in turn and look for it in a copy of the magazine. If it is there, remove that copy. If it is not, the note cannot be written. Each removal uses up one magazine letter, so the answer is right. Each search and removal scans the magazine, so the cost is O(n × m) time and O(m) space. It is correct, but the repeated scans cost more than counting.

## Count the magazine letters

Count how many of each letter the magazine holds. Then go through the note. For each letter, take one off its count. If the count is already zero, that letter has run out, and the answer is `false`. Otherwise the note can still be written. Each string is read once, so the cost is O(n + m) time. The counts cover only 26 letters, so the space is O(1).

Walk the first example, note `crane` and magazine `nacer`:

| Step | Letter from note | Count before | Action |
|---|---|---|---|
| Build | from magazine | a1, c1, e1, n1, r1 | |
| 1 | c | 1 | use it, count becomes 0 |
| 2 | r | 1 | use it, count becomes 0 |
| 3 | a | 1 | use it, count becomes 0 |
| 4 | n | 1 | use it, count becomes 0 |
| 5 | e | 1 | use it, count becomes 0 |

Every letter had a count to spare, so the answer is `true`. The second example, `bloom` against `lobo`, fails at the letter m, which the magazine does not have at all.
