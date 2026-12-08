## Repeated division

A power of three keeps dividing by three until it reaches one. Any other number gets stuck at some value that is not a multiple of three, or goes below one. So the loop divides while the number is a multiple of three, then checks whether it ended at one. Zero and negative numbers are rejected first, because zero would loop forever. Each division removes one factor, so the time is O(log n), and the space is O(1).

Take 81. The value goes 81, 27, 9, 3, 1, so it ends at one and the answer is true. Take 10. It is not a multiple of three, so the loop stops at once with 10, which is not one, and the answer is false.

## Divisor of the largest power

Three to the nineteenth power is 1162261467. It is the largest power of three that fits in 32 bits. Every power of three up to that value divides it, and no other positive number does. So one modulo check decides the answer, in O(1) time and space. This is the answer to give when the follow-up forbids loops.

For 81, the check is 1162261467 % 81, which is zero, so the answer is true. For 10, the remainder is not zero, so the answer is false.

Both approaches are fast at this range. The first is easier to explain, and the second needs no loop at all.
