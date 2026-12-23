## Pattern

Binary search on the answer: guess a capacity, check it with one greedy walk, and rule out every capacity on one side of it.

## Key insight

If a capacity works, every bigger one works too, because the same loads still fit. So the capacities split once, into too small and big enough, and one check in the middle settles a whole side.

## Questions that lead there

1. Show `question`. If the ship's capacity were 5, how would you load these packages? How many days would it take?
2. Show `load-days`, then step through it. When does a package start a new day?
3. Why does leaving a package behind, when it still fits, never help?
4. What is the smallest capacity worth trying? Which capacity surely works?
5. How would you find the answer from there, with no cleverness? Show `each-capacity`, then step through it.
6. How many capacities could that be when the total weight is 25 million?
7. Capacity 9 works. What do you know about 10, without loading anything?
8. Capacity 7 needs too many days. What does that say about 6?
9. So which capacity would you check first? Show `halve-capacities`, then step through it.
10. When `mid` works, why does `hi` move onto `mid` and not below it?

## Traps

- **Rejecting an exact fit.** Ask: "9 takes exactly 2 days, and 2 are allowed. Does it work?" Let them run `two-day-exact-fit`.
- **Starting the search at the average load.** Ask: "Can one package weigh more than the average load?" Let them run `heavy-package-in-middle`.
- **Dropping the middle capacity when it works.** Ask: "Could that capacity itself be the smallest?" Let them run `example-1`, where the answer 6 is a middle capacity that works.

## Prerequisites

- A running sum over an array.
- Binary search on a sorted list.
