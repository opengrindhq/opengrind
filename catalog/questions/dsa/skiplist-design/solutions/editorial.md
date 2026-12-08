## Sorted layers with random heights

Keep every value in a bottom list, sorted. When a value is added, give it a random height: a node of height `h` is linked into the first `h` lists, with the bottom list as list 0. Each list above the bottom holds fewer nodes.

A search starts at the top list. It moves right while the next value is below the target, and drops down one list when it cannot move. When it reaches the bottom list, the next node is the first value at least as large as the target. The search checks whether that node holds the target.

Add runs the same walk and remembers the last node passed on each list. The new node is linked in right after those nodes, in every list up to its height. Erase runs the same walk. If the value is there, it unlinks one node from each list that holds it and returns true. If the value is not there, it returns false and nothing changes.

Why it is correct: each list stays sorted, because every change happens right after the last smaller node on that list. A walk that moves right only past smaller values lands on the first match if one exists.

Why it is fast: with heights chosen by a coin flip, about half the nodes on each list also appear on the list above. A search climbs a few levels and takes only a few steps on each, so the walk is about log n steps on average. Time is `O(log n)` on average per call, and space is `O(n)`, one node per value plus its links.

On Example 1, `calls` are add 5, add 2, add 5, search 2, erase 5, search 5, erase 7, search 7:

| Call | Answer | What is stored afterwards |
|---|---|---|
| add 5 | null | one copy of 5 |
| add 2 | null | 2 and 5, in order |
| add 5 | null | 2, 5, 5 |
| search 2 | true | the walk reaches 2 and finds it |
| erase 5 | true | one copy of 5 removed, one 5 left |
| search 5 | true | a 5 still remains |
| erase 7 | false | no 7 found, nothing changes |
| search 7 | false | no 7 in the collection |

The answers after the constructor are null, null, null, true, true, true, false, false, which matches the expected output.
