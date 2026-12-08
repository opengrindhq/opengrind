## Pattern

Two growing sets, one per list. Each new element can only add to the shared count in a few specific ways, so keep a running count instead of recounting.

## Key insight

A value becomes shared at the later of its two positions. So each new pair of values can change the shared count by at most two. Flags for which values each list has shown are enough to decide which of those changes happen.

## Questions that lead there

1. Count the shared values for the first two positions of the first example by hand. What changed from one position to the next?
2. Which new values can become shared at a given position? Only values from that position, or older ones too?
3. If a value shows up in `b` first, how do you notice when it shows up in `a` later?
4. What happens when the two new values at a position are the same?
5. How many flags do you need for each value, and how many updates does each position cause?

## Traps

- **Checking one side only.** Ask: what if the value arrives in the second list before the first one? Let them run `reversed-pair`.
- **Counting a matching position twice.** Ask: when the two new values are the same, how many values are newly shared? Let them run `same-first-value`.

## Prerequisites

- Arrays and a single pass over them.
- Flags or a set for values seen so far.
