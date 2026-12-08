A car starts at position 0 with speed 1, on an endless straight road where it may drive into negative positions. It follows a program made of two instructions:

- `A` (accelerate): the car moves forward by its current speed, and then its speed doubles.
- `R` (reverse): the car stays where it is. Its speed becomes -1 if it was positive, and 1 otherwise.

For example, the program `AAAR` takes the car to positions 1, 3 and 7, and then the speed becomes -1 while the car stays at 7.

Given a target position `target`, return the number of instructions in the shortest program that leaves the car at position `target`. The car may pass through the target on the way.

## Constraints

- `1 <= target <= 10^4`
