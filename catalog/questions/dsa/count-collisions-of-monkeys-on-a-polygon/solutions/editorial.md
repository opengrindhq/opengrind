## Try every pattern

Each monkey has only two moves, but the moves combine. Five monkeys already have 2 × 2 × 2 × 2 × 2 = 32 patterns.

The simplest way is to play out each pattern. Work out where every monkey lands. Then look for two kinds of collision: two monkeys on one corner, or two neighbours that swap corners and cross on the edge between them.

The picture below does this for a triangle. Compare the two green triangles with the six orange ones.

<figure data-figure="every-pattern"></figure>

Both checks are needed. On a square, two pairs of neighbours can swap. Every corner then still holds one monkey, so a check of the corners alone misses these collisions.

<figure data-figure="swaps"></figure>

Each monkey doubles the number of patterns. That makes `2^n` of them, and each takes `O(n)` work to check, so the time is `O(2^n × n)`. The space is `O(n)`, for one pattern. Thirty monkeys already have over a billion patterns.

## Subtract the two collision-free patterns

In the triangle, only two patterns had no collision. It is easier to count those than the rest.

So ask the opposite question: when does nobody collide? The picture below answers it for five monkeys. Watch the two monkeys where the direction changes.

<figure data-figure="safe"></figure>

A mix of directions always has a clockwise monkey with an anticlockwise one right after it. Those two cross. So nobody collides only when every monkey turns the same way, and there are two such ways.

The answer is therefore `2^n - 2`, for every `n` in the limits. Counting everything and taking away what we don't want is called complement counting.

### Work out the power

One question is left: `n` can be a billion, and doubling a number a billion times is slow.

Group the monkeys in blocks instead. Two blocks of the same size have the same number of ways to move. So one multiplication, a number by itself, gives the ways for a block twice as big. The picture below does this for 30 monkeys.

<figure data-figure="wall"></figure>

The bricks with no partner turn green. Together they cover each monkey exactly once, so their product is the whole power. This is called fast exponentiation, or repeated squaring.

The code takes the remainder modulo `10^9 + 7` after every multiplication. That doesn't change the final remainder, and it keeps the numbers small.

### The traps

The reduced power can be 1, even though the real power is huge. That happens at `n = 500000003`. Subtracting 2 then gives -1, and C++, Java and JavaScript keep it negative. Add `10^9 + 7` before the last remainder.

The product of two remainders can be close to `10^18`. It needs a 64-bit integer in C++ and Java, and `BigInt` in JavaScript.

### Cost

Each round halves the number of blocks. A billion monkeys take 30 rounds, so the time is `O(log n)`. Only three numbers are kept, so the space is `O(1)`.
