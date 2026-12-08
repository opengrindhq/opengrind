## Pattern

Tracking the running leader and streak across a streaming sequence without full simulation.

## Key insight

You do not need to rotate elements or use a queue. The contest can be simulated in a single linear pass: maintain the current leader and count consecutive wins. If a challenger exceeds the leader, the challenger becomes the new leader with a streak of 1. If no element reaches `k` consecutive wins before the end of the array, the maximum element is guaranteed to be at the front and will win every future round.

## Questions that lead there

1. What happens if you simulate each round by popping from the front and appending to the back?
2. If the current winner stays at the front, do the defeated elements ever get a chance to beat that winner later?
3. Once the largest value in the entire array reaches index 0, can any number ever defeat it?
4. If `k` is larger than the number of elements, how many rounds do you actually need to check before the winner is certain?

## Traps

- **Prematurely counting a win before any match.** Initializing streak to 1 awards the first element a win without playing. Ask: "Has the first element won any game before round 1 begins?" Let them run `trap-k-equals-one`.
- **Failing to return the overall maximum when the loop ends.** Returning -1 if no element achieves k wins in the first pass misses that the current leader is the array's maximum. Let them run `trap-no-streak-in-pass`.

- **Starting the challenger's streak at 0.** A challenger that just beat the champion has already won one round, so its streak is 1; starting at 0 makes the answer come out late. Let them run `streak-resets-several-times`.

## Prerequisites

- Linear array traversal.
- Tracking running maxima and state counters.
