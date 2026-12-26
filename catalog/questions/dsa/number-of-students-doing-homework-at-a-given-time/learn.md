## Pattern

Check every item once against a two-sided condition, and count the ones that pass.

## Key insight

A session has no breaks. So there are only two ways not to be working at a minute: the session is already over, or it has not begun. Two comparisons, `start <= query_time` and `query_time <= end`, rule out both. Everyone who passes is counted.

## Questions that lead there

1. Show `question`. Which of these students were working at the orange stripe? How did you decide?
2. Does one student's session change the answer for another student?
3. You could go through every minute of a session and look for `query_time`. How many checks is that for a session of 1,000 minutes?
4. Show `outside`. In what ways can a student not be working at the stripe? Step through it to see both.
5. Is there a third way, when a session has no breaks?
6. So which two comparisons tell you that a student is working?
7. Show `check-each`. Before each step, ask: does the count grow or stay?
8. What if a session starts at exactly the minute asked about? Show `strict-ends` and step through it. Which signs have to change?

## Traps

- **Leaving out the start minute.** Ask: "If a session starts at minute 5, is the student working at minute 5?" Let them run `exact-start-boundary`.
- **Leaving out the finish minute.** The other end counts as well. Let them run `exact-end-boundary`.
- **Checking only the finish.** Ask what the check says about a student who has not started yet. Let them run `has-not-started-trap`.
- **Checking only the start.** Ask what happens to a student who finished long ago. Let them run `single-inactive`.

## Prerequisites

- Reading two lists at the same position in one loop.
- The difference between `<` and `<=`.
