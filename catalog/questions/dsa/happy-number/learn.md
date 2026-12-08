## Pattern

Follow a chain of values that each come from the one before. The chain either reaches a fixed point or runs into a loop.

## Key insight

The chain is a path that can only repeat, never branch. So if it has not reached 1 yet, it is either still going or stuck on a loop. Two walkers moving at different speeds will meet if and only if there is a loop.

## Questions that lead there

1. What is one round of the process? Can you do it for 2147483647 by hand?
2. If a value repeats, what does the rest of the chain look like?
3. Could the chain run forever without repeating a value? Why not?
4. Do you need to remember every value, or only enough to notice a repeat?
5. If one walker moves faster than the other on a loop, what happens to them?

## Traps

- **Giving up after a fixed number of rounds.** Ask how many rounds a happy number can take. Let them run `six-rounds`.
- **Trusting a smaller sum.** Ask whether getting smaller always means getting to 1. Let them run `smaller-than-start-trap`.
- **Missing the loop.** Check what happens when the chain is 4, 16, 37, 58. Let them run `fifty-eight`.

## Prerequisites

- Digits of an integer and how to get them with division and remainder.
- Loops and simple variables.
