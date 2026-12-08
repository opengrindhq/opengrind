## Pattern

A process whose state changes in a few simple ways. Find the states that matter, and build the answer for each one from answers to simpler states.

## Key insight

Accelerating `k` times in a row lands on `2^k - 1`. A target between two such spots can be reached by overshooting and coming back, or by reversing early, backing up, and reversing again. Each option leaves a smaller distance to solve, whose answer is already known.

## Questions that lead there

1. If the car only accelerates, which positions can it reach, and in how many steps?
2. A target lies between two of those positions. What happens if the car drives past it and reverses?
3. Could the car reverse before it reaches the nearest landing spot? What does that cost, and where does it leave the car?
4. After a reverse, what is the car's speed, and what does that mean for the distance still to cover?
5. Once you have the options for one target, which smaller targets do you need answers for?

## Traps

- **Overshooting and coming straight back.** Ask whether reversing early could be cheaper. Let them run `overshoot-trap`.
- **Reversing once at the landing spot.** Ask what happens if the car backs up a step or two before the second reverse. Let them run `bounce-trap`.

## Prerequisites

- Powers of two and their sums.
- Filling in an array of answers from small to large.
