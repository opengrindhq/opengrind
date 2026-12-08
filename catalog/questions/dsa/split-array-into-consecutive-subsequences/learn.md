## Pattern

A sorted list that has to be cut into pieces with a rule about each piece. Greedy choices work well here, because every number has at most a few places it can go.

## Key insight

Each number either extends a run that ends just below it or starts a new one. Extending is never worse than starting, and when two runs can take a number, the shorter one should take it, since it is the one most at risk of falling short of three.

## Questions that lead there

- For a number, how many runs could it join, and what decides between them?
- Why would a run of two be a problem, and what would fix it?
- If you only track how many runs end at each value, what do you still need to know about the numbers ahead?

## Traps

- Extending the first run found, instead of the shortest one: `shortest-chain-trap`.
- Starting a run that can never reach three numbers, because the two numbers after it are missing: `two-then-gap`.
- Equal numbers that each need a run of their own, when nothing follows them to build one: `all-equal-three`.

## Prerequisites

- Sorted arrays and runs of consecutive values
- Counting with a map
- Greedy choices and why they are safe
