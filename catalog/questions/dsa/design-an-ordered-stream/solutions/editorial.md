## Sort everything on every insert

Keep every pair that has arrived. On each insert, sort them by id. Start from the id the stream is waiting for, and walk up through the sorted list while the ids are consecutive. Hand out those values, and remember the last id handed out.

This is correct because the values that can go out always form a run of consecutive ids starting at the waited-for id. It does far more work than needed, because each insert sorts everything again. Time is O(n log n) per insert and space is O(n).

## One slot per id and a pointer

Give each id a slot in an array of n + 1 entries. An insert writes its value into the slot for its id. Keep a pointer to the next id to hand out, starting at 1.

After each write, move the pointer forward while its slot is filled, and collect the values it passes. Each id is passed once in the whole run, so the work adds up to O(n) for n inserts, and each insert costs O(1) plus the values it releases. Space is O(n).

## Walkthrough

Take n = 3 and inserts for id 2 ("bbbbb"), id 1 ("aaaaa") and id 3 ("ccccc"). Inserting 2 fills its slot, but the pointer is still at 1, so nothing goes out. Inserting 1 fills slot 1, and the pointer then moves past 1 and 2, returning "aaaaa" and "bbbbb". Inserting 3 fills its slot and returns "ccccc".
