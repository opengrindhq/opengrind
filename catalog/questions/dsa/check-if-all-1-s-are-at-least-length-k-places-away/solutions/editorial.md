## Compare every pair of 1s

Write down the positions of all the 1s. For any two of them, the distance between their positions, minus one, is at least the number of zeros between them. For neighbours it is exactly that number. So checking every pair covers the neighbours too, and it is correct: if every neighbouring pair has enough zeros, every other pair passes as well.

The work is quadratic in the number of 1s. A large array with a 1 every few places holds about 18,000 of them, which is over a hundred million pairs, too many to check. An array that is mostly 1s is worse.

## Remember the last 1

Only neighbours matter, and each 1 has exactly one neighbour before it. So we walk the array once and keep the position of the last 1 we saw. When we reach a new 1, the zeros between it and the last one are `i - last - 1`. If that is less than `k`, the answer is `false`. Otherwise we move `last` to `i` and go on.

Take `[1, 0, 0, 1, 0, 0, 0, 1]` with `k = 2`. The first 1 is at position 0. The next is at position 3, with `3 - 0 - 1 = 2` zeros between, which is enough. The third is at position 7, with `7 - 3 - 1 = 3` zeros between, which is also enough. The answer is `true`.

Time is O(n), one pass over the array. Space is O(1).
