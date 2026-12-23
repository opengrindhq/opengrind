## Pattern

Keep the keys grouped by use count, and each group in order of last use. Then the key to remove is always at a known place, and a hash map finds any key without a search.

## Key insight

A use raises one key's count by exactly one. So the key moves from its column to the bottom of the next one, and no other key moves. The key to remove is the top one in the column of the lowest count.

## Questions that lead there

1. Show `question`. After `get(5)`, which key should go when key 7 arrives, and why?
2. What must the cache remember about each key to apply the rule? Show `scan`, then step through it.
3. At `put(4, 40)`, how many keys does the scan read? What if 10,000 keys are stored and most puts bring a new key?
4. When a key is used, by how much does its count change? What happens to the other keys' counts?
5. Put the keys in a column for each count. Which column does a used key leave, and which one does it join?
6. Within one column, where must the used key go, so that the oldest use is always on top?
7. Which key is next to go, then? What must you know to find its column?
8. Show `count-columns`, then step through it. At `put(5, 50)`, keys 2, 3 and 4 share a column. Why does key 3 go, when key 2 came in first?
9. At `get(4)`, the column for count 1 empties. What is the lowest count now, and why is no search needed?
10. At `put(6, 60)`, key 5 goes though it was used last. Is that right?
11. What does one call cost now?

## Traps

- **Looking only at recency.** Ask what should happen to a key used three times, but not lately. Let them run `lru-only-trap`.
- **Breaking ties by arrival.** Ask which of two keys with the same count was used longest ago. Let them run `fifo-tie-trap`.
- **A put on a stored key that doesn't count as a use.** Ask what a write does to the key's count. Let them run `counts-after-rewrite`.
- **The lowest count left behind.** Ask what it is after a use takes the last key out of the lowest column. Step the picture of the columns to the get of key 4. Let them run `example-4`.
- **A cache of one.** Ask what the single slot holds after each put. Let them run `capacity-one`.

## Prerequisites

- Hash maps: finding a key's entry in one step on average.
- Linked lists or ordered sets: adding at the end, and removing a key from the front or the middle, without a scan.
- It helps to have solved the cache that removes the least recently used key.
