## Pattern

Two pointers, one through each sorted list, merging them by writing the smaller front each time.

## Key insight

Ids only go up in each list. So the smaller front id has no match left in the other list, and no waiting id is smaller. Its pair can be written now. When the two front ids are equal, write their sum once and move both indexes.

## Questions that lead there

1. Show `question`. What does the result hold for id 3? And for id 7?
2. How would you find out whether an id is in the other list too, with no cleverness? Show `scan`, then step through it.
3. Why does that way need a sort at the end? What do we know about the lists that it never used?
4. Show `walk`, and step once. The fronts have ids 1 and 2. Could `nums2` still hold a 1 further along?
5. So which pair can be written now, and which index moves?
6. What should be written when the two front ids are equal, and which indexes move? Step on to see it.
7. When `nums1` runs out, what is left to do? Why is no more comparing needed?
8. What if only `i` moved on a shared id? Show `written-twice`, then step through it.
9. How many pairs does the whole run write or add, at most?

## Traps

- **Moving only one index on a shared id.** Ask which list still points at the id they just wrote. Let them run `one-id-shared`.
- **Stopping when one list runs out.** Ask whether the other list is finished too. Let them run `first-only-tail`.
- **Keeping only shared ids.** Ask whether an id from one list belongs in the result. Let them run `disjoint-blocks`.

## Prerequisites

- Reading and writing pairs of numbers in a list.
- Moving an index through a list with a while loop.
