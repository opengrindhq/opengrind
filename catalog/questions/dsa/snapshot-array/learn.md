## Pattern

Store only the changes for each index, then search them by snapshot id.

## Key insight

Most elements don't change between two snapshots. Keep a list of (snapshot id, value) pairs only for the moments an element is set. A read becomes a search in that short, sorted list.

## Questions that lead there

1. If every snap copied the whole array, what would that cost in time and memory?
2. Between two snaps, how many elements actually change?
3. For one element, what do you need to remember about the moments it changed?
4. Given a snapshot id, how do you tell which stored value was current at that moment?
5. The stored ids are in increasing order. How quickly can you find the right one?

## Traps

- **Keeping only the latest value.** Ask: "What should get return for a snapshot taken before the last set?" Let them run `trap-old-value-after-set`.
- **Reading the first change after the snapshot.** Ask which of two values a snapshot should show when it falls between them. Let them run `trap-between-snaps`.
- **Several sets in one snapshot.** Ask what the snapshot should show after two sets in a row. Let them run `repeat-same-snap`.
- **Reading an element that was never set.** Ask what it holds. Let them run `min-length-no-snap`.

## Prerequisites

- Arrays and lists of pairs.
- Binary search on a sorted list, and which position it returns when the value is not in the list.
