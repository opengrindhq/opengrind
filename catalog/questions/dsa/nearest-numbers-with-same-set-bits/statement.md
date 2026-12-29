Given an integer `n`, return a list `[next, prev]`:

- `next` is the smallest integer greater than `n` with the same number of 1 bits as `n`. It always exists.
- `prev` is the largest positive integer smaller than `n` with the same number of 1 bits as `n`. If there is none, `prev` is -1.

The 1 bits are the 1s in the number's binary form. For example, 10 is 1010 in binary, so it has two 1 bits.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 1073741823`, so `n` has at most 30 bits in binary.
