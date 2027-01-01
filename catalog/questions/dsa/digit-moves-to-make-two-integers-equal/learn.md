## Pattern

A cheapest route over points, where each move costs the value it lands on, and the smallest total waiting always goes first.

## Key insight

No value is negative, so a route's total never goes down. The smallest total among the values waiting can't be beaten, so it is final.

## Questions that lead there

1. Show `question`. What does this route cost, and why can't the route use 23?
2. From 24, which values can one move reach? Draw each value as a point. What joins two points?
3. Is the first route to reach the target always the cheapest? Let them try 40 and 42 on paper, then show `two-routes`.
4. What one number should we keep for each value? What should happen when a lower one turns up?
5. Show `revisit`, then step through it. What changed 15 from 64 to 53?
6. If a value is corrected late, which work has to be done again?
7. Of all the values waiting, which total could no other route beat? Why?
8. Show `cheapest-first`, then step through it. Why may we stop when 15 is taken, while 34 still waits?
9. What does it mean if nothing is waiting and the target was never taken?

## Traps

- **Taking the route with the fewest moves.** Ask: "What does one more move cost if it lands on a small value?" Let them run `fewest-moves-trap`.
- **Checking only the two ends for primes.** Ask which values the rule covers. Let them run `prime-on-the-way`.
- **Letting a 9 carry over.** Adding 1 to 39 changes two digits. Let them run `carry-trap`.
- **Starting the total at 0.** Ask what the cost is when the two integers are equal. Let them run `same-value-nine`.

## Prerequisites

- Breadth-first search with a queue.
- A min-heap, which always hands back its smallest item.
- A sieve that marks the primes up to a limit.
