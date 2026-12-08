A number is *good* when a half-turn of each of its digits gives a valid number that is different from the original.

Turn every digit 180 degrees on its own, keeping each digit in its place:

- 0, 1 and 8 look the same after a turn.
- 2 and 5 turn into each other.
- 6 and 9 turn into each other.
- 3, 4 and 7 don't make any digit after a turn, so a number holding one of them is never valid.

A good number has to be valid, and its turned form has to differ from the number itself. A number made only of 0, 1 and 8 stays the same, so it isn't good.

Given `n`, return how many good numbers lie between 1 and `n`, both included.

## Constraints

- `1 <= n <= 10^4`
