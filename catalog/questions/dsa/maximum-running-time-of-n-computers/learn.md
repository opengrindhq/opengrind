## Pattern

Guess an answer, check it with a quick test, and search over the guesses, because a passing time stays passing for every shorter time.

## Key insight

For a running time T, a battery can add at most T minutes to the run, so count each battery as the smaller of its charge and T. If those capped amounts add up to at least n times T, the computers can all run for T minutes. Passing gets harder as T grows, so the largest passing T is the answer.

## Questions that lead there

1. What must be true for every computer to run for T minutes?
2. If one battery holds a billion minutes, how much of it can help a run of 5 minutes?
3. Does a time that works still work when you ask for a shorter one?
4. Given that, what can you do with a range of possible times, instead of trying each one?

## Traps

- **Taking the average charge.** Ask: "If one battery is huge and the rest are tiny, how long can two computers run?" Let them run `one-huge`.
- **Using the n-th largest battery.** Ask: "What happens to a spare battery after its first one drains?" Let them run `pool-leftovers`.
- **Forgetting the cap.** Ask: "Can one battery give a run more time than the run itself?" Let them run `one-huge`.
- **Overflowing the total.** Ask: "How big can the sum of all batteries get?" Let them run `sum-past-32-bits`.

## Prerequisites

- Sorting and summing arrays.
- Binary search over a range of answers, and why it needs a monotone check.
- Saying why a greedy share is safe, at least informally.
