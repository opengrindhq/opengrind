## Pattern

Count by building the answer one piece at a time: each new piece multiplies the count by a fixed number of ways.

## Key insight

Adding one order to a valid list of the others always has the same number of ways, whichever list you started from. The new pickup and delivery are two of the new positions, and the pickup must be the earlier of the two. So each order multiplies the count by i × (2i − 1).

## Questions that lead there

1. Count the valid lists for two orders by hand. Could you add the second order to a list for one order?
2. When order i joins a list of 2(i − 1) events, how many positions are there for its two events?
3. Of the ways to choose two positions, how many put the pickup first?
4. Does the number of ways to add the new order depend on which list you started from?
5. What is the largest number your running count can reach before you take the remainder?

## Traps

- **Reducing too late or too early.** Ask: "Can you divide a reduced number exactly?" Let them run `seven-orders`.
- **Overflow.** Ask: "What is the largest product in your loop, and what type holds it?" Let them run `eight-orders`.
- **Counting both orders of a pair.** Ask: "Does your count include a sequence where the delivery is first?" Let them run `six-orders` and check it against the answer by hand.

## Prerequisites

- Counting choices with binomial coefficients.
- Multiplying modulo a prime, with the remainder taken after each step.
