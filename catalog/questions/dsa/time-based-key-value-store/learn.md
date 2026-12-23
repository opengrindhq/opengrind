## Pattern

A hash map from each key to its own history, kept in time order, and a binary search in that history.

## Key insight

Each set comes later than the one before, so every key's times are already sorted. One look at the middle time then settles a whole side: either it and everything after it are too late, or everything before it is older than it.

## Questions that lead there

1. Show `question`. The key is set at times 2 and 6. What should a get at time 5 return, and why not the newest value?
2. So can we throw an old value away when a new one is set?
3. What would you keep for each key, and how would you answer a get with no cleverness at all? Show `scan`, then step through it.
4. Which get reads the most entries? What does that cost with 100,000 entries on one key?
5. Nobody ever sorted that list. Why is it in time order?
6. Show `halving`. The middle time is after the query. Which times can you cross out with that one look?
7. The middle time is not after the query. Is it the answer yet? Which times could still be better? Step through it.
8. What does it mean when every time is crossed out?

## Traps

- **Keeping only the newest value.** Ask whether a get at an earlier time can still need the old one. Let them run `trap-latest-only`.
- **Searching for the first time at or after the query.** Between two stored times that lands one entry too far. Let them run `trap-next-not-prev`.
- **Stopping at a middle time that is early enough.** It is only the best so far. In `example-4`, ask what the get at time 20 would return if the first look ended the search.
- **Forgetting the empty answers.** The key may never have been set, or every entry may be too late. Let them run `no-sets` and `before-first`.

## Prerequisites

- Hash maps, and lists that grow at the end.
- Binary search for a value in a sorted list.
