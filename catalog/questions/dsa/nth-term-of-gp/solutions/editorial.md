## Multiply one term at a time

The first term is `a`. Every later term is the one before it times `r`, so term `n` is `a` times `r` multiplied in `n - 1` times. A loop can do exactly that, reducing modulo `10^9 + 7` after each multiplication. It is correct and simple, but it takes up to 10^8 multiplications. O(n) time, O(1) space.

On example 1, `n = 4`, `a = 3`, `r = 2`: the terms are 3, 6, 12 and 24. Three multiplications by 2 reach 24.

## Square the power

Multiplying `r` in `n - 1` times is the same as raising `r` to the power `n - 1` and multiplying by `a`. Build that power by repeated squaring. Keep a result, starting at 1, and a base, starting at `r`. Each round, multiply the result by the base if the lowest bit of the exponent is 1, then square the base and shift the exponent right by one bit. The exponent halves every round, so about 27 rounds cover `n` up to 10^8. O(log n) time, O(1) space.

Walkthrough on example 1: the exponent is `n - 1 = 3`, binary 11. Round 1: the bit is 1, so the result becomes 2, the base becomes 4, and the exponent becomes 1. Round 2: the bit is 1, so the result becomes 2 times 4 = 8, the base becomes 16, and the exponent becomes 0. The result is 8, and multiplying by `a = 3` gives 24.

Reduce after every multiplication. Two numbers below 10^9 + 7 multiply to under about 10^18, which fits in 64 bits. JavaScript uses BigInt because ordinary numbers lose precision at that size. For `n = 1` the exponent is 0, so the answer is just `a`.
