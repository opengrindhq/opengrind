## Pattern

Two views of the same data kept in step: one by key, one by how often each key is used.

## Key insight

A use raises a key's count by exactly one, so the key only ever moves to the group just above its old one. Keep, for each count, the keys in order of use. Then the key to remove is at the front of the lowest group, and nothing has to be searched.

## Questions that lead there

1. When the cache is full and a new key arrives, which key should go? How would you find it?
2. If you scan every key each time, how long does one put take when the cache is large?
3. When a key is used, which group does it leave, and which group does it join?
4. Within one count, which key should go first?
5. When the group with the lowest count empties, what happens to the lowest count?
6. Does a `get` on a missing key change anything?

## Traps

- **Ignoring counts.** Ask what happens to a key that has been used three times but not recently. Let them run `lru-only-trap`.
- **Breaking ties by age.** Ask which of two keys with the same count is the right one to remove. Let them run `fifo-tie-trap`.
- **Writing a key again.** Ask whether a put on a key that is already there counts as a use. Let them run `counts-after-rewrite` and see which key survives.

## Prerequisites

- Hash maps with constant-time lookup and insert.
- Ordered lists or sets that remove from the front and the back.
- Keeping a running minimum as values change.
