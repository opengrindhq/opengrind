## Count the flips of each bulb

There can be a billion bulbs and a billion rounds, and we want only one number at the end.

Start with one bulb. Round `i` flips bulb `b` when `i` divides `b`. So the bulb is flipped once for each of its divisors. It starts off, and every two flips cancel out. It ends on exactly when its number of divisors is odd.

The simplest way is to count the divisors of every bulb. Two divisors that multiply to `b` are partners, so we can count both at once. We test `d = 1, 2, 3` and so on, and stop when `d × d` passes `b`. Beyond that point, every divisor is the partner of one we have already tested.

The picture below walks the first example, one bulb at a time. Watch which bulbs get an odd count.

<figure data-figure="flip-counts"></figure>

Bulbs 1, 4 and 9 end on. The method is correct, because it counts every flip. But one bulb takes up to `√b` tests, so all of them take O(n × √n) time. For a billion bulbs that is far too slow. It keeps a few counters, so it uses O(1) space.

## Count the perfect squares

Bulbs 1, 4 and 9 are 1 × 1, 2 × 2 and 3 × 3. To see why, look at the pairs of rounds behind each count.

If round `d` flips bulb `b`, then round `b / d` flips it too. The picture below shows this on the third example, with seven bulbs. Two partner rounds turn blue together and add two flips, which cancel. Watch what happens at bulb 4.

<figure data-figure="pairs"></figure>

Round 2 is its own partner, because 2 × 2 = 4. It adds a single flip, so the count is odd.

That can happen only when `d × d = b`. So a bulb ends on exactly when its number is a perfect square, a whole number times itself. We no longer need to look at the bulbs. We only need to count the squares from 1 to `n`.

The squares up to `n` are 1 × 1, 2 × 2, up to `k × k`, where `k` is the largest whole number with `k × k <= n`. There are `k` of them. That `k` is the square root of `n`, rounded down. For `n = 10` the root is about 3.16, so the answer is 3.

### Where it goes wrong

**Leaving out `n` itself.** Bulb `n` may be a square too. The picture below counts the squares one by one on the second example, with a loop that runs only while the square is below `n`.

<figure data-figure="one-short"></figure>

It returns 3, but bulb 16 is on as well, so the answer is 4. The test must be `<=`.

**Rounding to the nearest whole number.** For `n = 8` the root is about 2.83. Rounding gives 3, but 3 × 3 = 9 is past the last bulb. The answer is 2.

**Trusting a decimal root.** A square root computed with decimals can land slightly off. Python's `math.isqrt` works in whole numbers. The other versions check the whole numbers on either side and correct the root.

### Cost

One root and a couple of checks take the same time for any `n` allowed here. So this is O(1) time and O(1) space.
