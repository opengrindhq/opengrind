## Pattern

Remember something about each value you have already passed, so each new position is checked against one stored fact instead of every earlier position.

## Key insight

For a value, the earlier copy closest to the current position is its most recent one. If that copy is too far, every older copy is too far too.

## Questions that lead there

1. How many pairs must be checked if you try every pair? How many with a limit of k?
2. For one value, which earlier position is the closest?
3. If the most recent copy is too far away, can an older copy be close enough?
4. What do you need to store about each value so you can find its most recent position quickly?
5. Does the question count a pair exactly k apart as a match?

## Traps

- **Saying yes for any repeat.** Ask whether the distance matters in the question. Let them run `far-repeat`.
- **Missing a pair exactly k apart.** Ask whether k itself is allowed. Let them run `exact-boundary`.
- **Remembering only the first position of a value.** Ask what happens when a value's first copy is far away but a later copy is close. Let them run `later-copies-close`.
- **Trying every pair in a large array.** Ask how many checks that is for 100,000 numbers. Let them run `far-large`.

## Prerequisites

- Hash maps: store a value, look it up quickly.
- Reading an array once, left to right, while keeping a little state.
