## Pattern

One pass through the input, carrying the extremes seen so far.

## Key insight

Each list is sorted, so its ends are its extremes. A new list only needs the lowest and highest values from the lists before it. Two running numbers stand in for every earlier list.

## Questions that lead there

1. Why can you ignore the middle of each list?
2. If two values come from the same list, does that count? What does that rule stop you doing?
3. For a new list, which earlier value makes the widest gap going down? Which makes the widest gap going up?
4. Does checking both directions every time cover every pair of lists?
5. What do you need to remember about the earlier lists, and what can you forget?

## Traps

- **Overall extremes.** Ask whether both extremes must come from different lists. Let them run `same-list-trap`.
- **One direction only.** Ask which earlier value could pair with the new list's smallest. Let them run `one-way-trap`.
- **Updating too early.** Ask which list the lowest value can come from once you have updated it. Let them run `self-pair-trap`.
- **Equal values.** When every value is the same, the answer is 0. Let them run `all-equal-lists`.

## Prerequisites

- Reading a sorted list from its two ends.
- Tracking a running minimum and maximum in one pass.
