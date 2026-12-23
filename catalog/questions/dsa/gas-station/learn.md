## Pattern

A greedy single pass: keep a running balance, and move the start forward when the balance falls below zero.

## Key insight

A car that runs dry reached every stop on its way with 0 or more in the tank. Starting at one of those stops means starting with 0, which is no better. So one failure rules out every start in the stretch. The total is checked once at the end, because a reset forgets the fuel that was lost.

## Questions that lead there

1. Show `question`. What decides whether the car can drive one leg?
2. A stop covers its own leg. Is it a good start?
3. How would you find the start with no cleverness at all? Show `every-start`, then step through it.
4. How many legs could that be for 100,000 stops?
5. In that grid, the cars from stops 0, 1 and 2 all ran dry after stop 2. How much did the first car hold when it reached stop 1? How much does a car that starts there hold?
6. So when a car runs dry, which starts can you cross out, and which stop do you try next? Show `walk`, then step through it.
7. The pass never drives the candidate through the early stops. Where would the tank be lowest on those legs? Show `low-point`, then step through it.
8. What does any lap end with, if the circle has less fuel than it uses? Show `short`, then step through it.
9. How many times does the pass look at each stop?

## Traps

- **The first stop that covers its own leg.** Ask: "Does covering one leg mean the car gets round?" Let them run `first-positive-trap`.
- **No check on the total.** Ask: "If the circle has less fuel than it uses, what should come back?" Let them run `total-not-checked-trap`.
- **Resetting when the tank is exactly 0.** The car still arrives, so the start stays. Moving on would skip the smallest answer. Let them run `all-zero-stops`.

## Prerequisites

- Running totals over an array.
- Saying why a greedy step is safe, at least informally.
