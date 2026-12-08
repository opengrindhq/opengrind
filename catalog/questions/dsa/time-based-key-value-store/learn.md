## Pattern

Store each key's history in time order, then search it for the last entry at or before a time.

## Key insight

Timestamps arrive in increasing order, so each key's history is already sorted. A query asks for the last entry not after a time, which is a search in a sorted list. Keeping the times in their own list makes that search quick.

## Questions that lead there

1. If a key has been set at several times, which entry answers a query in between two of them?
2. Do you need the older values once a newer one is set?
3. How would you find the last time not after a query, with a lot of entries to look through?
4. The times arrive in order. What does that say about the list they make?
5. What should the answer be when nothing was stored yet?

## Traps

- **Keeping only the newest value.** An older value can still answer a query at an earlier time. Let them run `trap-latest-only`.
- **Searching for the first time after the query.** That lands one entry too far when the query falls between two times. Let them run `trap-next-not-prev`.

## Prerequisites

- Lists that stay in order as items are added.
- Searching a sorted list for a position in logarithmic time.
