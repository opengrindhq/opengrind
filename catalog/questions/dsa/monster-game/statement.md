Level 1 holds a single monster of power 2. Every monster makes new monsters in the next level, and how many depends on its power.

A monster of power `p` makes `(p * p + 1) % modulus` new monsters. They have the powers 0, 1, 2 and so on, one monster of each, up to that number minus one. When the number is 0, it makes none. The new monsters then make the level after theirs in the same way.

<figure data-figure="question"></figure>

Given `levels` and `modulus`, return how many monsters there are in the first `levels` levels together, taken modulo `modulus`.

## Constraints

- `1 <= levels <= 10`
- `3 <= modulus <= 50`
