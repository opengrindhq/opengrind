## Scan in order

An index `i` matches when `i mod 10` equals `nums[i]`. Because the values are digits from 0 to 9, a match is a plain comparison of two small numbers.

Walk the indexes from 0 upward. At each index, compute `i mod 10` and compare it with the value stored there. The first index that matches is the smallest one, so return it at once. If the walk ends without a match, return -1.

Take the third example, `[5, 6, 0, 8, 4]`:

| Index `i` | `i mod 10` | `nums[i]` | Match? |
|---|---|---|---|
| 0 | 0 | 5 | no |
| 1 | 1 | 6 | no |
| 2 | 2 | 0 | no |
| 3 | 3 | 8 | no |
| 4 | 4 | 4 | yes, return 4 |

The walk checks each index once and stops at the first match. The time is O(n), where n is the length, and the space is O(1), since only the current index is held.

Stopping at the first match matters. A later index can also match, but the question asks for the smallest one, so the walk never needs to look past it.
