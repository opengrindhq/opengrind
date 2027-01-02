## Pattern

An invariant: find what every move keeps, then check only that. Here it is the greatest common divisor (gcd), found with Euclid's algorithm.

## Key insight

A subtraction leaves the gcd of the two coordinates unchanged. A doubling keeps it or doubles it. It starts at 1, so it is always a power of two. And when it is one, undoing moves always gets back to `(1, 1)`.

## Questions that lead there

1. Show `question`. Which moves make a coordinate bigger, and which can make one smaller?
2. How would you look for the target with no cleverness at all? Show `search`, then step through it.
3. How would that search ever return false? How many points could it hold for a target near a billion?
4. Try `(6, 4)`, `(6, 6)` and `(9, 6)` by hand. Which ones can you not reach?
5. Stand on the target and look back. How do you undo a doubling? How do you undo a subtraction?
6. Both coordinates are odd. Which undo is possible, and what can you do straight after it? Show `undo`, then step through it.
7. Show `stuck`, then step through it. Why does no undo ever break a piece of 3?
8. Would the same happen with pieces of 2? What does a halving do to a row that is one piece of 2?
9. So which shared factors are allowed? How do you find the largest one quickly? Show `shared-factor`, then step through it.
10. How can you tell that a number is a power of two without a loop?

## Traps

- **Asking for no shared factor at all.** Ask which two moves reach `(2, 2)`. Let them run `equal-even`.
- **Asking for an even shared factor.** Ask what is left of 6 once its 2 is gone. Let them run `equal-six`.
- **Searching move by move.** It works on small targets, even with a good limit. Let them run `limit-with-one` and see it run out of time.

## Prerequisites

- Remainders, and what it means for a number to divide another.
- Binary digits and the `&` operator, for the last check.
