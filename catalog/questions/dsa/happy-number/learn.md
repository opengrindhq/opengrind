## Pattern

Follow a chain where each value decides the next one. It either reaches the value you want or goes round a loop, and two walkers at different speeds tell you which.

## Key insight

The same value always leads to the same next value, so a chain that comes back to a value never leaves that loop. A walker moving two steps a round gains one step on a walker moving one. So on a loop it must land on the slower one.

## Questions that lead there

1. Show `question`. What is one round? What does 97 turn into?
2. When the chain reaches 1 you can stop. When can you stop and say no?
3. Could the chain find new values for ever? How big can the sum of a ten-digit number's squares be?
4. If a value shows up a second time, what comes after it?
5. How would you notice that a value came back? Show `remember`, then step through it.
6. How many values does the set hold? Could you notice the repeat while keeping only two numbers?
7. Two runners go round a track, one twice as fast. What happens? Show `meet`, then step through it. How much does the lead grow each round?
8. Why can't the fast walker jump over the slow one?
9. What if the chain reaches 1? Show `reach-one`, then step through it. Why is it enough to watch the fast walker?

## Traps

- **Giving up after a fixed number of rounds.** Ask how they chose the number. Let them run `six-rounds` against a limit of four.
- **Trusting a smaller sum.** Ask whether getting smaller always means getting to 1. Let them run `smaller-than-start-trap`.
- **Checking only for 1.** Ask what the code does on a chain that never gets there. Let them run `fifty-eight`: it never stops.
- **Watching only for the starting value to come back.** The start may be outside the loop. Let them run `eleven-loops`: 11 leads into the loop and never comes back, so the code never stops.
- **Starting both walkers on the same number.** They look as if they have met before they move. Let them run `seven`.

## Prerequisites

- Getting a number's digits with division and remainder.
- Loops, and a set for "have I seen this?".
