## Pattern

Factors come in pairs, so a short search gives the whole list if you keep both halves of each pair.

## Key insight

Each factor below the square root of n has a partner above it. Gather the small factors in order, then the partners in reverse, and the joined list is every factor in increasing order. Only the numbers up to the square root need testing.

## Questions that lead there

1. What is the simplest way to list every factor of n? How long does that take for 1,000?
2. If d divides n, what else divides n?
3. Which of d and its partner is the smaller one when d is small?
4. As d grows toward the square root, what happens to its partner?
5. How do you get the factors in increasing order from the two halves?
6. Where should the square root itself go, and how many times?

## Traps

- **Stopping at the square root.** Ask what happens to the partners above it. Let them run `past-the-root`.
- **Counting from zero.** Ask which position the first factor sits in, and where your index points. Let them run `first-factor`.
- **Listing the square root twice.** Ask how many times a square root is a factor. Let them run `square-root-once`.

## Prerequisites

- Testing whether one number divides another, with the remainder operator.
- Lists, and joining or reversing them.
- Square roots as a bound for a loop.
