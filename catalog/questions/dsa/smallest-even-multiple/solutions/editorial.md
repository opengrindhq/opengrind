## Check the parity of n

A multiple of both 2 and `n` has to be a multiple of `n`. The smallest multiple of `n` is `n` itself. So the only question is whether `n` is also a multiple of 2.

If `n` is even, it already is, and the answer is `n`. If `n` is odd, it isn't, and the next multiple of `n` that is even is `2n`, because `n` times 2 always has the factor 2. Nothing between `n` and `2n` is a multiple of `n`, so `2n` is the smallest.

Take `n = 3`. Three is odd, so it fails. The next multiple of 3 is 6, which is even. The answer is 6.

Take `n = 8`. Eight is even, so the answer is 8 at once.

The work is one remainder check and at most one multiplication. That is O(1) time and O(1) space.
