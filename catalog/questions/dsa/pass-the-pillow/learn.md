## Pattern

Act the walk out first, then notice that it repeats. Once a walk repeats, only your place inside one trip matters.

## Key insight

The pillow goes from person 1 to person `n` and back in `2 * (n - 1)` seconds, and then the same trip starts again. Whole trips change nothing. Inside a trip, the pillow's distance from person 1 is the smaller of two counts: the seconds so far and the seconds left.

## Questions that lead there

1. Show `question`. Who has the pillow after one second, and after two? Where does it go next?
2. How would you act this out in code? What do you have to remember from one second to the next?
3. Show `walk`, then step through it. When does the pillow turn around? Which seconds look the same?
4. With four people, how many hand-offs take the pillow from person 1 to person 4? How many bring it back?
5. Show `trip-length`, then step through it. Why is a trip not `2 * n` seconds?
6. Who has the pillow after one whole trip? After two? What does that say about a very large `time`?
7. Show `whole-trips`, then step through it. How do you write "seconds into its trip" in code?
8. You are 5 seconds into a trip of 6. How far is the pillow from person 1?
9. Show `smaller-count`, then step through it. Why does the smaller count never give the wrong person?

## Traps

- **Wrapping around at the end.** Ask: "Can person 3 hand the pillow to person 1?" Let them run `turn-back-trap`.
- **Counting people, not hand-offs.** A trip of `2 * n` seconds is too long. Ask: "Who hands the pillow to whom on the way out?" Let them run `period-trap`.
- **Using only the seconds so far.** `1 + t` is right on the way out and wrong on the way back. Let them run `turn-back-trap`.
- **Using only the seconds left.** `1 + cycle - t` is wrong on the way out. Let them run `long-line-one-second`.
- **Forgetting that people are numbered from 1.** Leaving out the `1 +` is one person short. Let them run `example-1`.

## Prerequisites

- A loop that keeps two variables up to date.
- Remainders: what is left after taking out whole groups.
