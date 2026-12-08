## Greedy on the last two bits

Look at the number once it is odd. Halving an even number is always right, so only odd numbers need a choice: going down to an even number or going up to one. Either way the next move is a halving, so the question is which neighbour reaches a power of two sooner.

Compare the remainders after dividing by four. If the number leaves remainder 1, going down clears the low bits and the number keeps halving from there. If it leaves remainder 3, going up carries through the low bits, and the number gets more trailing zeros. The one exception is 3 itself: going down to 2 reaches 1 after two moves in all, and going up to 4 takes three, so 3 always goes down.

Take `n = 6`. It is even, so halve it to 3. Now 3 is the exception, so subtract one to get 2, then halve to get 1. That is three moves, which matches the first example.

Each move either halves the number or moves it one step, and halving is the common case, so the loop runs about as many times as there are bits in `n`. That is O(log n) time and O(1) space.

Trying both neighbours of every odd number only works with memoisation: without it the branches double at each odd step and are far too many at 2^31. With it, only about two distinct values appear per level, but the greedy rule needs no table at all.

The language needs care at the top of the range. `n + 1` is one more than the largest 32-bit integer when `n` is `2^31 - 1`, so the solutions do the arithmetic in a wider type.
