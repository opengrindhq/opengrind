## Scan every filled index on each find

Keep the number held at each index. For find, go through all the filled indices, and return the smallest one that holds the number, or -1 if there is none.

This is correct and simple to write. But a find costs as much as the number of filled indices, and half of 10^5 calls can be finds, each walking half of 10^5 filled indices. That is billions of steps in all.

## A min-heap of indices for each number, cleaned up on find

Keep two maps. One records the number each index holds now. The other records, for each number, a min-heap of the indices that have held it.

On change, record the new number for the index, and push the index onto the heap of its new number. Do not remove the old entry. It stays behind as a stale entry.

On find, look at the top of that number's heap. If the index no longer holds the number, pop it and look again. The first index that still holds the number is the smallest valid one, so return it. If the heap runs empty, return -1.

Walk through example 2. Indices 9, 2 and 7 are pushed onto the heap for 3, so its top is 2. Index 2 changes to 8, which pushes 2 onto the heap for 8 and leaves a stale 2 on the heap for 3. find(3) now pops the stale 2 and returns 7. Index 7 changes to 8, and find(3) returns 9. find(8) finds 2 and 7 on its heap, both still valid, and returns 2.

Each entry is pushed once and popped at most once, so the total work over all calls is about the number of calls times log of the heap size. Space is the number of calls.
