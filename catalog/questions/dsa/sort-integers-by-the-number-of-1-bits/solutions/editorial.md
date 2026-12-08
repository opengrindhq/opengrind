## Sort by bit count, then by value

Every value gets a key: first the number of 1 bits in its binary form, then the value itself. Sorting by that key puts the values with fewer 1 bits first. Values with the same count are then ordered by size.

The tie-break matters. A sort that uses only the count keeps the input order between equal counts, and the statement asks for ascending values there.

Walk through the first example, `arr = [12, 7, 3, 9, 6]`:

| Value | Binary | 1 bits | Key (count, value) |
|---|---|---|---|
| 12 | 1100 | 2 | (2, 12) |
| 7 | 111 | 3 | (3, 7) |
| 3 | 11 | 2 | (2, 3) |
| 9 | 1001 | 2 | (2, 9) |
| 6 | 110 | 2 | (2, 6) |

Sorted by key: (2, 3), (2, 6), (2, 9), (2, 12), (3, 7). The answer is `[3, 6, 9, 12, 7]`.

Counting the bits of one value takes time proportional to the number of bits, about 14 for values up to 10000. Sorting the keys takes O(n log n) time, and the output needs O(n) space.
