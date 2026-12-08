## Keep a list of copies and search it

Keep every copy in one list. insert scans the list to see whether the value is already there, then appends. remove scans for a copy and deletes it. get_random picks a random position. Picking is constant time, but each scan can touch every copy, so insert and remove are O(n).

## A list of copies, and for each value the positions of its copies

Keep every copy in one list with no gaps. Keep, for each value, a set of the list positions that hold a copy of it. insert appends the copy and adds its position to that value's set. It returns true only if the set was empty before. remove picks any position from the value's set. If it is not the last slot, the last copy in the list moves into it, and the moved value's set swaps the old last position for the new one. Then the list drops its last entry. get_random picks a random position, so a value with more copies is picked more often.

Take the first example, with the calls `insert 5`, `insert 5`, `insert -3`, `remove 5`:

| Call | List | Sets | Returns |
|---|---|---|---|
| insert 5 | 5 | 5: {0} | true |
| insert 5 | 5, 5 | 5: {0, 1} | false |
| insert -3 | 5, 5, -3 | 5: {0, 1}, -3: {2} | true |
| remove 5 | -3, 5 | 5: {1}, -3: {0} | true |

The removed copy was at position 0, so the last copy (-3) moved into slot 0. Its set changed from {2} to {0}, and the list dropped the old last entry. Every call is constant time on average, and the structure takes O(n) space.
