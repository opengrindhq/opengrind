## Keep a list in recency order and scan it

Keep the entries in one list, least recent first. A get scans for the key, moves that entry to the end and returns its value. A put on a key already present does the same and replaces the value. A put of a new key on a full cache first drops the entry at the front.

This is correct. But every call scans up to the whole cache. With a capacity of 3,000 and 200,000 calls, that is hundreds of millions of comparisons. Time is O(capacity) per call, space O(capacity).

## Hash map plus a doubly linked list

Use two structures, each doing one job. A hash map finds the node for any key in constant time on average. The nodes sit in a doubly linked list, most recent at the front, with sentinel nodes at both ends so that no edge case needs its own code. Each node knows its neighbours, so cutting it out and putting it at the front takes a fixed number of pointer changes, whatever the cache size.

A get that hits finds the node through the map, moves it to the front and returns its value. A put on a full cache drops the node just before the tail sentinel and removes its key from the map.

Walk through capacity 3: put 5, put 6, put 7, get 5, put 8. The order runs from most to least recent.

| Call | Order after the call | Result |
|---|---|---|
| put(5, 50) | 5 | |
| put(6, 60) | 6, 5 | |
| put(7, 70) | 7, 6, 5 | |
| get(5) | 5, 7, 6 | 50 |
| put(8, 80) | cache is full, so 6 goes: 8, 5, 7 | |

Time is O(1) on average per call, space O(capacity).
