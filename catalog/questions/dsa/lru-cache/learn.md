## Pattern

Keep the entries in the order they were last used, so the one to drop is always at the end.

## Key insight

Finding a key and finding the least recently used entry are two jobs. A lookup table answers the first. Entries linked in recency order answer the second, provided a link can be cut and reattached without a search. Each get or put that touches an entry moves it to the front. Eviction then takes whatever sits at the back.

## Questions that lead there

1. Which operation is slow if the keys sit in one plain list? How many comparisons does a get take for 3,000 keys?
2. What does a successful get do to the order of the entries?
3. If an entry could move to the front in constant time, what would you need to know about its neighbours?
4. How do you find an entry from its key without scanning the list?
5. When a put needs room, which entry is the one to drop, and how do you reach it quickly?
6. What must happen to the lookup table when an entry is dropped?

## Traps

- **Get doesn't count as a use.** Ask which key should go when a new one arrives after a get. Let them run `get-keeps-key`.
- **Treating an overwrite as no use.** Ask what a put on an existing key should do to its place in the order. Let them run `put-refreshes-key`.
- **Evicting on an overwrite.** Ask: "Does a put on a key already stored need any room?" Let them run `overwrite-on-full-cache`.
- **A cache of one.** Ask what the single slot holds after each put. Let them run `capacity-one-evicts`.

## Prerequisites

- Hash maps: average constant-time lookup by key.
- Doubly linked lists: removing and inserting a node when you hold its pointer.
