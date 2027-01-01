## Multiply every pair

A product can be divisible by `k` even when neither number is. With `k = 4`, the numbers 2 and 6 work, because 2 × 6 = 12. So we can't judge a number alone.

The simplest way is to try every pair. Multiply the two numbers, divide by `k`, and count the pair when nothing is left over.

The picture below does this on the first example. The grid has a cell for every pair, and green cells are the ones that count.

<figure data-figure="every-product"></figure>

It is correct, because no pair is skipped. But 100,000 numbers make about 5 billion pairs. That is O(n²) time and O(1) space, which is too slow.

## Group the numbers by their shared factor with k

Much of each number doesn't matter. Take 6 with `k = 4`. We can write 6 as 2 × 3. The 2 helps to build a 4, and the 3 doesn't.

So we keep only the part a number shares with `k`. It is the largest number that divides both, called the greatest common divisor, or gcd. The gcd of 6 and 4 is 2, and so is the gcd of 10 and 4. To `k`, 6 and 10 are the same number.

The picture below finds the shared part of each number and counts how many numbers have it. Watch six numbers become three groups.

<figure data-figure="shared-parts"></figure>

Now we compare groups instead of numbers. Multiply their two shared parts. If `k` divides the result, every pair between the two groups works, so we add the two sizes multiplied together.

A group also meets itself. When its shared part times itself is divisible by `k`, any two of its `c` numbers work. That makes `c × (c - 1) / 2` pairs.

The picture below fills one cell for each meeting. Here 6 checks settle all 15 pairs.

<figure data-figure="group-pairs"></figure>

### Why the shared part is enough

Say `x` shares the part `g` with `k`. Then `k / g` is still missing, and the rest of `x` has no factor in common with it. So the partner must supply all of `k / g` itself.

Whatever the partner supplies also divides `k`, so it lies inside the partner's own shared part. Checking the two shared parts therefore gives the same answer as checking the two numbers.

A tempting shortcut counts a pair only when one number is itself divisible by `k`. On `nums = [2, 6]` with `k = 4` it returns 0, but the answer is 1. Each number supplies half of the 4.

### Cost

Every shared part divides `k`, so there are at most `d` groups, where `d` is how many divisors `k` has. No `k` up to 100,000 has more than 128.

Finding one gcd takes O(log k) steps, and comparing the groups takes O(d²). The total is O(n log k + d²) time. The groups take O(d) space.

The count can pass 32 bits. With `k = 1` and 100,000 numbers, all 4,999,950,000 pairs work. The product of two shared parts can reach 10 billion, so it needs 64 bits too.
