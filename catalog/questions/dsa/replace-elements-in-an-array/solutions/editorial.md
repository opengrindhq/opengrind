## Scan the array for every operation

Each operation names a value, but the array is reached by index. Before we can replace the value, we have to find where it sits.

The simplest way is to look. For each operation, check the slots from the left until one holds the old value. Write the new value there and stop. No value appears twice, so there is never a second match.

The picture below runs four operations on `nums = [6, 3, 8, 1, 5]`. The grid has a row for each operation and a column for each slot. A cross is a slot checked for nothing, and green is where the old value was.

<figure data-figure="scan"></figure>

This is correct, because it does exactly what the question says. But look at the crosses: almost all the work is searching. One operation can check the whole array, so `n` values and `m` operations take O(n × m) time. With 100,000 of each, that can reach 10 billion checks. It changes the array in place, so it needs O(1) extra space.

## Remember where each value sits

An operation changes a value, but its slot stays where it is. When 8 becomes 2, the 2 sits at the index the 8 had. So once we know every value's index, we can keep that knowledge right without ever searching again.

Keep a map from each value to its index. Fill it with one pass over `nums`. Then, for each operation:

1. Look up the old value's index, and take the old value out of the map.
2. Write the new value into the array at that index.
3. Put the new value into the map with the same index.

The picture below runs the same four operations. Watch the third one: it replaces 2, which wasn't in the array at the start. The first operation recorded it, so one lookup still finds it. Then compare the grid with the one above: one slot in each row, and no crosses.

<figure data-figure="positions"></figure>

A map that finds an entry by its key like this is called a hash map.

### Why every lookup is right

At the start, the map holds the index of every value in the array. An operation changes one slot. It also takes out the entry for the value that left, and adds one for the value that came in. No other value moved, so the map matches the array again before the next operation.

Step 3 is the one people forget. Without it, `one-slot-long-chain` fails: its second operation asks for a value the map has never heard of.

### Why one lookup per value isn't enough

It is tempting to leave the array alone at first. Record each operation as old → new, then look up every value of the array once at the end.

<figure data-figure="one-lookup"></figure>

The 8 became 2, and that 2 became 7, but one lookup stops at 2. Following the record until it runs out is wrong too. The 6 became 8 in the last operation, and the record's 8 → 2 belongs to the first 8. The record has lost the order of the operations. The map of indexes doesn't need it, because we carry out each operation as we reach it.

### Cost

Filling the map takes `n` steps. Each operation is one lookup, one removal, one write and one insert, all constant time on average. That is O(n + m) time. One value leaves the map as another joins, so it always holds `n` entries: O(n) space.
