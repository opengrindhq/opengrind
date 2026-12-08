## Count every triple

Take each triple `(i, j, k)` and XOR the values of both parts from scratch. Compare the two results and count the matches.

There are about n³/6 triples, and each costs up to n steps to XOR. That is O(n⁴) time with O(1) space. With 300 values it is far too slow.

## Count triples with prefix XORs

Store `prefix[m]`, the XOR of the first `m` values. The XOR of any part is then two stored values XORed together: `prefix[j] ^ prefix[i]` for the first part, and `prefix[k + 1] ^ prefix[j]` for the second. Checking one triple now takes constant time. There are still about n³/6 triples, so this is O(n³) time and O(n) space.

## Count matching prefix values

Two parts have equal XOR when `prefix[j] ^ prefix[i]` equals `prefix[k + 1] ^ prefix[j]`. XORing both sides with `prefix[j]` cancels it out, so the condition becomes `prefix[i] == prefix[k + 1]`. The middle index `j` does not matter for that test. It only has to lie between `i` and `k`.

So for each pair of positions `i < m` with equal prefix values, there are `m - i - 1` valid choices of `j`. Walk the positions once. Keep, for each prefix value seen so far, how many positions had it and the sum of those positions. At position `m`, add `count × (m - 1) - sum` for that value.

On `[4, 4, 1, 5]`, the prefix values are 0, 4, 0, 1, 4:

| m | Prefix value | Earlier positions with this value | Added | Total |
|---|---|---|---|---|
| 0 | 0 | none | 0 | 0 |
| 1 | 4 | none | 0 | 0 |
| 2 | 0 | 0 | 1 × (2 − 1) − 0 = 1 | 1 |
| 3 | 1 | none | 0 | 1 |
| 4 | 4 | 1 | 1 × (4 − 1) − 1 = 2 | 3 |

The answer is 3. The walk visits each position once, with a hash map lookup, so the time is O(n) and the space is O(n).
