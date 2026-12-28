## Multiply N times

Two things make this hard. When `X` and `N` are both a billion, the full power has nine billion digits, far too many to store. And multiplying a billion times takes too long.

The first is easy to fix: take the remainder after every multiplication, not once at the end. Say the product is 243 and `M` is 100. That is two whole 100s and 43 left over. Multiply by 3 again, and the two whole 100s become six whole 100s. They never touch the remainder, so we can drop them right away.

The picture below does this for `X = 3`, `N = 11` and `M = 100`. The grey part of each product is dropped, and the green part is the new `result`.

<figure data-figure="one-at-a-time"></figure>

Every number stays small, and the answer is right. But this is one multiplication for each copy: O(N) time and O(1) space. The test `large-max` asks for a billion of them, which is too slow.

## Repeated squaring

The loop never uses the fact that all the copies are equal. If they are equal, so are all pairs of them. Work out `base × base` once, and it stands for every pair. That one multiplication leaves half as many numbers to multiply.

If their count `n` is odd, one has no partner. Multiply that one into `result`, then pair up the rest.

The picture below runs this on the same 11 copies of 3. Each brick stands for the two bricks above it. Watch the green bricks, the ones that go into `result`.

<figure data-figure="brick-rows"></figure>

Brute force took 11 steps along the top row. Here four rows are enough, and a billion copies need only 30.

This is called repeated squaring, binary exponentiation or fast exponentiation. "Binary" is there because the green bricks hold 1, 2 and 8 copies, and 11 is 8 + 2 + 1, or 1011 in binary. In the code, `n & 1` is 1 when `n` is odd, and `n >>= 1` halves it, rounding down.

### Why it is right

At every step, `result` times all the bricks still left has the same remainder as the full power. Pairing two bricks doesn't change their product. Moving a brick into `result` doesn't either. And taking a remainder drops only whole `M`s. When no bricks are left, `result` is the answer.

### The traps

**Never reducing the base.** Squaring doubles the number of digits, so the base must be reduced each round too. The picture below shows a version that forgets, on the test `overflow-trap`.

<figure data-figure="base-overflows"></figure>

**Too few bits.** Two remainders below a billion can multiply to almost 10¹⁸. That fits in 64 bits but not in 32, so C++ and Java use `long long` and `long`. A JavaScript number is exact only up to about 9 × 10¹⁵, so that code uses BigInt. The test `power-of-two` catches both mistakes.

**Squaring too early.** Use the base first, then square it. In the other order every brick is twice as big as it should be. On the test `single-power`, `N` is 1 and the answer is `X` itself, but the wrong order gives its square.

### Cost

Each round halves `n` and does at most two multiplications. That is O(log N) time. Only `result`, `base` and `n` change, so it is O(1) space.
