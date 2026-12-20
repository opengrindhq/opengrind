## Pattern

Keep the entries in order of last use, so the one to drop is always at one end. Keep a hash map beside them to find any key without a scan.

## Key insight

The cache has two jobs: finding a key, and knowing which key was used longest ago. A hash map does the first. A doubly linked list, kept most recent first, does the second. A node that knows both its neighbours can be cut out and put at the front with a few link changes.

## Questions that lead there

1. Show `question`. What does each call ask, and what must the cache remember between calls?
2. After `get(5)`, which key should go when the cache is full? Why not 5, which came in first?
3. What is the plainest way to keep the order of use? Show `scan`, then step through it.
4. In that list, how many entries does one call read? What if 3,000 keys are stored and 200,000 calls are made?
5. Which of the two jobs makes the list slow? What finds a key in one step?
6. A map keeps no order. What could keep the order, and still let one entry move to the front without a search?
7. To cut a node out of a linked list, what must you reach besides the node itself? Why do both links help?
8. Show `map-and-list`, then step through it. At `get(5)`, watch the arrow from the map and the node marked next to go.
9. At `put(8, 80)`, which node goes, and what else must change besides the list?
10. What does one call cost now?

## Traps

- **A get that doesn't count as a use.** Ask which key should go after a get on the oldest one. Let them run `get-keeps-key`.
- **An overwrite that doesn't count as a use.** Ask what a put on a stored key does to its place in the order. Let them run `put-refreshes-key`.
- **Dropping a key on an overwrite.** Ask: "Does a put on a stored key need any room?" Let them run `overwrite-on-full-cache`.
- **The dropped key left in the map.** Ask what a later get on that key would return. The map and the list must change together.
- **A cache of one.** Ask what the single slot holds after each put. Let them run `capacity-one-evicts`.

## Prerequisites

- Hash maps: finding a key's entry in one step on average.
- Linked lists: removing and adding a node when you hold it.
