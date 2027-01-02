## Try every divisor

`b` is too long to hold as a normal integer. So even asking "does 12 divide `b`?" takes some work.

Long division answers it. Read `b` one digit at a time and keep only the part left over. Joining a digit to the leftover gives `leftover × 10 + digit`. Take out every whole 12, and keep the rest. The 12s taken out stay multiples of 12 whatever digits follow, so they never matter again.

The picture below reads 45764 this way, from the first example. Watch the last column: the leftover stays below 12, however long `b` is.

<figure data-figure="read-digits"></figure>

Now we can test any number. The answer divides `a`, so it is at most `a`. Count down from `a`, and skip the numbers that don't divide it. For each one that does, read `b` and see what is left over. The first number that leaves nothing divides both, and it is the largest.

<figure data-figure="every-divisor"></figure>

This is correct but slow. With `a` at a billion and `b = "1"`, we count through a billion numbers to reach the answer, 1. That is O(a + k × d) time, where `a` has `k` divisors and `b` has `d` digits. The extra space is O(1).

Each read of `b` also starts from nothing. The next approach reads it once.

## Reduce then Euclid

One read, for `a` itself, already tells us enough.

Cut 45764 into pieces of 12. The last piece is the leftover, 8. A number that divides 12 divides every whole piece, so only the last piece can stop it from dividing `b`. The picture tests 6 and then 4.

<figure data-figure="same-divisors"></figure>

So `a` and `b` have the same common divisors as `a` and the leftover. The greatest one is the same too. The huge number is gone: we need the greatest common divisor of 12 and 8.

Both numbers are small now, and the same step works again. Cut 12 into pieces of 8, and 4 is left. So 8 and 4 have the same answer as 12 and 8. Keep going until nothing is left over. This is called Euclid's algorithm.

<figure data-figure="shrink"></figure>

### Why it's correct

Every step swaps a pair for a smaller one with the same common divisors. The leftover gets smaller each time, so it must reach 0. Then the smaller number of the pair divides the larger one. Nothing larger than itself can divide it, so it is the answer.

The trap is to stop one step early and return the leftover of `b`. With `a = 6` and `b = "10"`, the leftover is 4, but 4 doesn't divide 6. The answer is 2. When `a` divides `b`, the leftover is 0, and the loop never runs. The answer is then `a`.

### Cost

Reading `b` takes one small step for each of its `d` digits. After any two steps of the second loop, the larger number has dropped to less than half. So that loop takes O(log a) steps, a few dozen at most for a billion. The time is O(d + log a) for each query.

We keep only a few small numbers, so the extra space is O(1) for each query, besides the answers. The largest is `leftover × 10 + digit`, just under ten billion. That is too big for 32 bits, so use a 64-bit type in C++ and Java.
