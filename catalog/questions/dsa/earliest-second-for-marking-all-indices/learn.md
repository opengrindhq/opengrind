## Pattern

Binary search on the answer, with a check that compares the work due before each mark with the free seconds before it.

## Key insight

For one chosen second, mark each position at its last listing by then. Taking the marks in time order, the decrements due before each must fit in the seconds no earlier mark uses. Waiting longer never hurts, so one check settles every second on one side.

## Questions that lead there

1. Show `question`. What can you do in second 1? Can position 1 be marked there?
2. Forget the earliest second. Could you tell whether everything can be marked by second 6? What would you need to know?
3. Position 3 is listed in seconds 1, 2 and 6. Where would you mark it, and why does waiting cost nothing?
4. Once the marks are placed, which seconds are left for decrements?
5. How many decrements must be done before the first mark? And before the second one?
6. What tells you that a second is too early? Show `weigh-marks`, then step through it.
7. Every mark passes. In what order would you do the decrements?
8. With no cleverness, how do you find the earliest second? Show `each-second`, then step through it.
9. Everything can be marked by second 6. What does that say about second 7? If second 4 fails, what about second 3?
10. So which second should you check first? Show `halve-seconds`, then step through it.
11. When the middle second passes, why does `high` move onto it and not below it?

## Traps

- **Counting mark seconds as free.** Ask: "Second 2 is a mark. Can it also hold a decrement?" Let them run `tie-trap`, where that version returns 3, not 4.
- **Marking at the first listing.** Ask how much time the first listing leaves for the decrements. Let them run `wait-for-decrements`, where that version returns -1.
- **Checking each position alone.** Ask: "Who else needs those same free seconds?" Let them run `five-mixed`, where that version returns 8, not 11.
- **Stopping once everything is listed.** Ask whether there was time for the decrements. Let them run `all-equal-ones`, where that version returns 4, not 8.
- **Forgetting that there may be no answer.** Ask what the search returns when no second passes. Let them run `one-position-too-big`.

## Prerequisites

- Binary search on a sorted list.
- Sorting pairs by their first value.
- Running totals.
