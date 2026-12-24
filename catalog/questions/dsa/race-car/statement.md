A car stands at position 0 of an endless straight road, with speed 1. It may drive into negative positions. It follows a program made of two instructions:

- `A` (accelerate): the car moves by its current speed, then the speed doubles.
- `R` (reverse): the car stays where it is. Its speed becomes -1 if it was positive, and 1 if it was negative.

For example, after `AAAR` the car is at position 7 with speed -1.

<figure data-figure="question"></figure>

Given an integer `target`, return the number of instructions in the shortest program that leaves the car at position `target`. The car may pass the target on the way, and its final speed doesn't matter.

## Constraints

- `1 <= target <= 10^4`
