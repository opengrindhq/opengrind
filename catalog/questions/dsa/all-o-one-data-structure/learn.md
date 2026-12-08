## Pattern

Keep the counts in order as they change, so the two ends of the order are always the answers.

## Key insight

A count only ever moves by one. So when a key's count changes, its new place is next to its old place. Keep one group per count that is in use, in count order, and the lowest and highest groups give the answers in constant time.

## Questions that lead there

1. How would you answer a query right now? What does it cost when there are many keys?
2. When one key's count goes up by one, where does it end up among the other counts?
3. Why is it enough to keep one group per count, not one per key?
4. How do you find the group a key is in, and the group it moves to?
5. When a group empties, what happens to the lowest or highest answer?

## Traps

- **Keeping a key at zero.** Ask whether a key with no count should still be stored. Let them run `zero-count-trap`.
- **Ties.** Several keys can share the top count, and any one of them is right. Let them run `three-way-tie`.
- **Empty structure.** A query on nothing returns an empty string. Let them run `empty-start-queries`.

## Prerequisites

- Hash maps and sets, with constant-time lookup on average.
- Doubly linked lists, including sentinel nodes at both ends.
