Level 1 holds a single monster with power 2. Each monster with power `p` makes `(p * p + 1) % modulus` monsters in the next level, one for each power from 0 up to that count minus one. Monsters in each new level make the level after them in the same way.

Given `levels` and `modulus`, return the total number of monsters across the first `levels` levels, taken modulo `modulus`.

## Constraints

- `1 <= levels <= 10`
- `3 <= modulus <= 50`
