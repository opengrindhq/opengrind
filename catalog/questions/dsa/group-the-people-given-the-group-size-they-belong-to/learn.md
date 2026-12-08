## Pattern

Sort people into buckets by a key, and close each bucket as soon as it holds the number of people its key asks for.

## Key insight

Each person says the size of the group they need. People asking for the same size are interchangeable, so one waiting list per size is enough. A list is complete exactly when it reaches its size, so the groups come out in one pass.

## Questions that lead there

1. Take one person. Who could be in the same group as them?
2. How do you know a group is complete?
3. If six people ask for threes, how many groups is that? Can one list hold them all?
4. What do you need to track for each size while you walk through the people?
5. What happens to a waiting list once it has become a group?

## Traps

- **Putting everyone of one size in one group.** Ask how many groups six people asking for threes make. Let them run `six-threes`.
- **Keeping only one group open.** Ask what happens to a group still filling when a different size arrives. Let them run `interleaved-pair`.
- **Reusing a list after it is recorded.** Ask whether the recorded group is still the same list. Let them run `six-twos`.

## Prerequisites

- Lists and dictionaries keyed by a value.
- Counting how many items a bucket holds.
