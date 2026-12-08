## Pattern

A rule that picks the better of two moves at each step, where one of the moves is always the same.

## Key insight

Dividing an even number is always the best move. The only choice is at an odd number, and the best neighbour is the one whose binary form ends in more zeros after the next halving. Checking the last two bits settles it.

## Questions that lead there

1. Which moves are forced, and which ones involve a choice?
2. Write out the paths from 5 and from 7. Which neighbour is better each time?
3. What do the last two bits of an odd number tell you about its neighbours?
4. Is there an odd number that breaks the rule you found? Check 3 by hand.
5. Could the answer be found without trying both neighbours every time?

## Traps

- **Forgetting the special case of 3.** Ask what happens from 3 going up. Let them run `three`.
- **Always going down.** Ask whether going down is always the shorter path from an odd number. Let them run `fifteen`.
- **Overflow near the top.** The largest input is 2^31 - 1, and adding one to it breaks a 32-bit integer. Ask what the largest number is that the program ever has to hold. Let them run `top`, the largest input.

## Prerequisites

- Division and remainders, and how to reason about them with powers of two.
- Greedy choices and why a local rule can be safe.
