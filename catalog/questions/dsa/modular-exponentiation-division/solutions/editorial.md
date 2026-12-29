## Multiply B times, then try every multiplier

Two things are hard here. With `A` and `B` both a billion, the full power has nine billion digits. So we can keep only what is left over after dividing by `M`. But then we can't divide by `C` any more.

Take `A = 2`, `B = 9`, `C = 8` and `M = 11`. The full sum is 512 ÷ 8 = 64, which leaves 9. Keep only remainders, and 512 has already become 6. But 6 ÷ 8 isn't a whole number.

The power itself is safe to reduce. Dropping whole 11s after each multiplication never changes the last remainder, because a whole 11 times anything is still whole 11s.

For the division, **multiply instead.** Look for a number that turns 8 into 1, when whole 11s are dropped. The picture below tries 1, 2, 3 and so on. Watch where each product lands.

<figure data-figure="try-each"></figure>

The number is 7, because 8 × 7 = 56 is five whole 11s and 1 more. Now see what multiplying by 7 does to 512:

- 512 × 7 = 64 × 8 × 7 = 64 × 56.
- 56 counts as 1, so this leaves the same as 64 does.

The 8 is gone, and we never needed the full 512. Its remainder 6 gives 6 × 7 = 42, which leaves 9.

This number is called the modular inverse of `C`. It exists because `C` and `M` share no factor above 1.

It works, but the power takes `B` multiplications, and the search can take up to `M` tries. That is O(B + M) time, with both up to a billion, and O(1) space. Each half needs a faster way.

## Power, then multiply by the inverse

### The power

The copies of `A` are all equal, so all pairs of them are equal too. One multiplication, `base × base`, gives every pair at once. That halves how many numbers are left. If their count `n` is odd, one has no partner, so multiply it into `power`.

In the picture below, each brick stands for the two above it. Watch the green bricks, the ones that go into `power`.

<figure data-figure="brick-rows"></figure>

Nine copies took four rows. A billion copies take 30. This is called repeated squaring, or binary exponentiation.

### The number that undoes C

We want a count of 8s that comes to 1, when whole 11s are free. We know two lengths to start from: 11 takes no 8s, and 8 takes one.

Cut 11 by 8, and 3 is left over. So 3 is an 11 with one 8 taken away: its count is −1. We have made a shorter length out of ones we knew. Do it again with 8 and 3, and keep going down to 1.

The picture below does this. Each green leftover becomes the blue piece in the next row, and the table keeps its count.

<figure data-figure="measure-down"></figure>

Check any column of the table. Length 2 has count 3, and 3 × 8 = 24 is two whole 11s and 2 more.

The last count is −4. Adding a whole `M` of 8s adds only whole 11s, so −4 + 11 = 7 works just as well. It is the same 7 the slow search found.

This is the extended Euclidean algorithm. Plain Euclid only keeps the lengths, and "extended" means keeping the counts too.

### Why it is right

Each new length and its count come from the two before by the same subtraction. So every count stays true.

The lengths always reach 1. A number that divides both `C` and `M` divides every leftover, and the last leftover divides both of them. Since `gcd(C, M) = 1`, that last one is 1.

### The traps

**Using `C^(M - 2)` as the inverse.** That is Fermat's little theorem, and it needs `M` to be prime. On the test `fermat-trap`, `M` is 9 and `C` is 2. The shortcut gives 2, but 2 × 2 = 4, not 1. It returns 7, and the answer is 4.

**Leaving the count negative.** In C++, Java and JavaScript, `%` keeps the minus sign. Add `M` before the last multiplication.

**Too few bits.** Two remainders below a billion multiply to almost 10¹⁸. That needs a 64-bit integer, or BigInt in JavaScript.

### Cost

The power takes one round for each halving of `B`, so O(log B). In the measuring, two cuts at least halve the length, so that takes O(log M). Together that is O(log B + log M) time. Only a few numbers are kept, so it is O(1) space.
