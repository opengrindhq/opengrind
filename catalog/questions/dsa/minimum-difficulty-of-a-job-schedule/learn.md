## Pattern

Cut a row into a fixed number of runs, where each run has a cost, and make the total as low as possible. Add one run at a time.

## Key insight

The newest day must start at some job. The jobs before it are the same question with fewer jobs and one day fewer, and that answer is already known.

## Questions that lead there

1. Show `question`. What does one day cost? What happens to an easy job on the same day as a hard one?
2. How would you find the best schedule with no cleverness at all? Show `every-split`, then step through it.
3. What does a box marked ∞ mean?
4. Look at the two orange boxes. Why must they have the same answer?
5. How many different boxes can there be for 300 jobs and 10 days?
6. Now count from the front. Suppose you know the lowest cost of the first few jobs with one day fewer. What does the newest day add?
7. Where can the newest day start? Show `one-day-more`, then step through it.
8. Why does walking the start backwards make the hardest job cheap to find?
9. At the last step, how would you read off which jobs each day does?

## Traps

- **Changing one row in place.** Ask: "When you read a box, how many days does it stand for?" Let them run `pair`.
- **Cutting into equal blocks.** Ask: "Does the length of a day change its cost?" Let them run `rising`.
- **Cutting at the biggest jumps.** Ask: "Could the hardest job hide some of its neighbours?" Let them run `example-1`.
- **Allowing an empty day.** Ask: "Can a day do nothing here?" Let them run `pair`.
- **Forgetting the case with no schedule.** Let them run `no-room`.

## Prerequisites

- Arrays, and keeping a running maximum.
- Recursion, and why a repeated question is worth answering once.
