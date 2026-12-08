## Keep a list and search it on every call

Store the values in a plain list. get_random is then one random index, which is O(1). But insert has to search the list to refuse a duplicate, and remove has to find the value and shift everything after it. Both take O(n) time. This is correct and fine for a handful of calls, but the largest tests fill the set with tens of thousands of values and then remove and insert again and again, so the searching adds up and this approach is too slow there.

## A list plus a map from value to position

Keep two things: the values in a list, packed with no gaps, and a map from each value to its index in that list.

- insert: if the value is in the map, return false. Otherwise append it and record its index.
- remove: look up the value's index. Take the last value off the list and move it into that slot, then update the moved value's index in the map. If the removed value was the last one, there is nothing to move.
- get_random: pick a random index into the list.

Every operation is average O(1) time, and the space is O(n).

Take example 3. Insert 10, 20 and 30. The list is `[10, 20, 30]` and the map says 10 is at 0, 20 at 1 and 30 at 2. Now remove 20. The last value, 30, moves into slot 1 and the map records 30 at 1. The list becomes `[10, 30]`. Remove 10 next: 30 moves into slot 0, giving `[30]`. A get_random now can only return 30. Removing 20 again returns false, because it is no longer in the map.
