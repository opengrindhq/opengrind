## Check every multiple of d

A number counts when it passes two tests. It is a multiple of `d`, and its only primes are 2, 3 and 5.

The first test is easy to satisfy: walk `d`, `2d`, `3d` and so on, up to `n`. For the second, divide the number by 2 for as long as 2 goes in. Do the same with 3 and 5. If 1 is left, there was no other prime, so count it.

The picture below runs this with `n = 60` and `d = 6`. Watch the lower row, which shows what is left of each multiple.

<figure data-figure="every-multiple"></figure>

Only 42 fails, because it is 2 × 3 × 7 and the 7 is left over.

This is correct, since every multiple gets its own test. But there are `n / d` multiples, and each takes up to about `log n` divisions. With `n` at a billion and `d = 1`, that is a billion numbers to test. Only 1,530 of them count. The time is O((n / d) log n) and the space is O(1).

We want to reach the numbers that count without walking past all the others.

## Build only the numbers that count

Start with what `d` asks for. A multiple of `d` is `d` times something, so it holds every prime of `d`, at least as many times as `d` does. It also works the other way: a number that holds all of those primes is a multiple of `d`.

So split `d` into its primes. The picture below takes them out of 6, one prime at a time.

<figure data-figure="needs"></figure>

A multiple of 6 needs at least one 2 and one 3. It may have more of either, and any number of 5s.

What if something is left over? Then `d` has a prime that isn't allowed, and every multiple of `d` carries it. Nothing can count, so the answer is 0. That is what happens with `d = 7`.

<figure data-figure="leftover"></figure>

When 1 is left, we can build the numbers directly. Start each prime at the number of times `d` needs it. Then use three loops: one adds 2s, one inside it adds 3s, and the innermost adds 5s. Each loop stops when its product passes `n`.

The picture below builds them for the same example. Watch each new cell light up its number in the row of multiples.

<figure data-figure="build"></figure>

Nine numbers are built, and all nine count. 42 is never built, so it never needs a test.

### Why it is correct

Every whole number splits into primes in exactly one way. So two different cells never give the same number, and nothing is counted twice.

Nothing is missed either. Any number that counts has some number of 2s, 3s and 5s, each at least what `d` needs, so it has a cell. A loop can stop at the first product past `n`, because multiplying again only makes it bigger.

The common slip is to ignore what is left over from `d`. With `n = 100` and `d = 7`, that version takes nothing out of 7 and counts 34 numbers. The answer is 0.

### Cost

A number up to `n` holds at most `log₂ n` factors of 2, and fewer 3s and 5s. Three nested loops give O((log n)³) time. For a billion, that is 1,530 numbers at most. Splitting `d` takes at most about 30 divisions. Only a few counters are kept, so the space is O(1).

In C++ and Java, keep the products in 64 bits. A product just under a billion, times 5, is past what 32 bits can hold.
