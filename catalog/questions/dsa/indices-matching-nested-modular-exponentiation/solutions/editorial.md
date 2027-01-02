## Multiply one copy at a time

The rule is short, but the numbers in it are not. With `a` and `b` both 1000, `a` to the power `b` has 3,001 digits. No ordinary integer type holds that.

Look at what an entry asks for first. It needs two powers, one inside the other. The inner one leaves a digit, and the outer one is built from that digit. The picture below works out both entries of the example in the statement.

<figure data-figure="entry-by-entry"></figure>

So everything rests on one job: a power, then its remainder. We never need the full power, because the remainder can be taken after every multiplication.

Say the product so far is 16 and we divide by 10. That is one whole 10 and 6 left over. Multiply by 2, and the whole 10 becomes two whole 10s. It never reaches the remainder, so we can drop it at once.

The picture below does this for the entry `[2, 6, 5, 35]`. Watch the modulus change: the inner power keeps remainders by 10, the outer one by 35.

<figure data-figure="copy-by-copy"></figure>

Each product is a remainder below 1000 times a number of at most 1000, so it stays below a million. But there is one multiplication for each copy. Call the largest exponent C. This takes O(n C) time, up to 200,000 multiplications here. That passes, but an exponent of a billion would not.

## Repeated squaring with remainders

The loop never uses the fact that all the copies are equal. If they are, so are all pairs of them. Work out `base × base` once, and it stands for every pair. One multiplication leaves half as many numbers.

If the count is odd, one copy has no partner. Multiply that one into `result`, then pair up the rest.

The picture below runs this on the same entry. Each brick stands for the two bricks above it. Watch the green bricks, the ones that go into `result`.

<figure data-figure="pair-the-copies"></figure>

The first approach needed 11 steps for this entry. Here 6 rounds are enough, and an exponent of 1000 takes only 10. This is called repeated squaring, or binary exponentiation. Python has it built in, as `pow(base, exp, mod)`.

### Why it is right

At every round, `result` times all the bricks still left has the same remainder as the full power. Pairing two bricks keeps their product. Moving a brick into `result` does too, and a remainder drops only whole moduli. When no bricks are left, `result` is the remainder we want.

### The traps

**Shrinking the exponent.** It is tempting to replace `b` by `b mod 10`, since the first step works by 10. But that 10 belongs to the product, not to the number of copies. The picture below lists the last digits of the powers of 2, for the test `reduced-exponent-trap`.

<figure data-figure="last-digits"></figure>

**Mixing up the two moduli.** The inner power goes with 10 and the outer one with `m`. Using `m` for both returns an empty list on `example-4`, where the answer is `[0]`.

**A modulus of 1.** Dividing by 1 always leaves 0. Every exponent here is at least 1, so the first multiplication already gives 0. Starting `result` at `1 % mod` would also cover an exponent of 0.

### Cost

Each round halves the exponent and does at most two multiplications. That is O(n log C) time, at most 4,000 multiplications here. Apart from the answer, which can hold all n indices, only a few numbers are stored.
