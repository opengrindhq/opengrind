## Pattern

Move each end of a stretch to the nearest boundary inside it, then count by dividing.

## Key insight

Only the rounds at the two ends of a session can be broken. The first complete round starts at the first multiple of 15 at or after the login. The last one ends at the last multiple of 15 at or before the logout. Every round between them is complete.

## Questions that lead there

1. Show `question`. Which of these rounds were you there for from start to finish? What went wrong with the others?
2. How would you answer it slowly, one round at a time? What two things would you ask about each round?
3. How would you turn a clock time into one number? Step through `minutes`, and stop when the logout comes out smaller than the login. What does that tell you?
4. In the middle of a session, can a round be incomplete? So where can one be?
5. You log in while a round is running. When does the first round you can see from its start begin?
6. You log out while a round is running. When did the last round you saw to its end finish?
7. Step through `edges`. How do two numbers of minutes become a count of rounds?
8. Does anything change when the session crosses midnight? Step through `past-midnight`.
9. What if you log in and out during the same round? Work out the count, then step through `inside-one`.

## Traps

- **Moving the login back.** Ask: "Were you there when that round began?" Let them run `logs-in-mid-round`, then show the picture mid-round.
- **Always moving the login to the next round.** Ask: "What if you log in at the very minute a round starts?" Let them run `exact-boundaries`. Going one round further returns 0 there, and the answer is 1.
- **Dividing the length of the session.** Ask: "Does a session of 50 minutes always hold three rounds?" Let them run `example-1`. The length alone gives 3, and the answer is 2.
- **Forgetting the extra day.** Ask: "Which number is larger, the login or the logout?" Let them run `example-2`, then show the picture minutes.
- **Returning a count below zero.** Ask: "What does your subtraction give when both times fall inside one round?" Let them run `no-full-round`, then show the picture inside-one.
- **Adding the day too late.** Ask: "Did this session really cross midnight?" Checking after both times have moved adds a day in `no-full-round` and returns 95.

## Prerequisites

- Reading a time of day on a 24-hour clock.
- Whole-number division, and what a multiple is.
