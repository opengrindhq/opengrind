## Fill one slot at a time

Changing one number of the array changes what all the others must multiply to. So we can't count each slot on its own.

We can add the slots one by one. Every number in the array divides `k`, and so does the product of any few of them. So keep one count for each divisor of `k`: how many arrays of the current length have that product.

With one slot, every count is 1. To add a slot, pick the number it holds. The other slots must then make the rest, and the row above already has that count.

The picture below does this for the first example, 3 slots and product 12. Watch the blue counts, which are the ones each new count adds up.

<figure data-figure="slot-by-slot"></figure>

It is correct, because every array has exactly one last number, so it is counted once. This is dynamic programming: each row is built from the one before.

The trouble is the number of rows. Take 10,000 queries, each with 10,000 slots and product 8192. That is about ten billion additions. With `d` divisors in a product, the time is O(q · (k + n · d²)) for `q` queries. The space is O(d), for one row.

## Share out the primes

Break the product into primes: 12 is 2 · 2 · 3. Every number in the array is made of these primes. So building an array means handing each prime to a slot. A slot that gets nothing holds 1.

### One prime

Start with only the two 2s. A slot may take both, so this isn't the same as picking two different slots. The picture below shows all six ways, then writes each one as a line of 2s and dividers.

<figure data-figure="copies"></figure>

With `e` copies and `n` slots, the line has `e` copies and `n - 1` dividers, so `n + e - 1` spots. Choosing which spots hold the copies fixes the whole line. That gives C(n + e - 1, e) ways. This trick is called **stars and bars**.

### All the primes

Where the 2s went puts no limit on where the 3 can go. So the counts multiply, as the next picture shows.

<figure data-figure="every-array"></figure>

Six ways for the 2s times three places for the 3 gives 18. No array appears twice, because a number splits into primes in only one way.

### Finding the primes

Try 2, 3, 4 and so on, and divide out each one as often as it goes in. The picture below does this for the last example, 2 slots and product 150.

<figure data-figure="split"></figure>

We can stop once `p * p` is larger than what is left. Anything left above 1 is then a single prime. It has one copy, so it has `n` places to go. The first example ends this way, with the 3.

### The traps

Using C(n, e) gives every copy a slot of its own. For 2 slots and product 4 that returns 1. The answer is 3, for `[1, 4]`, `[2, 2]` and `[4, 1]`.

Forgetting the prime that is left over is the other slip. On the first example it returns 6, not 18.

Take care with the modulus too. Once a number is reduced, you can't just divide it. Java, C++ and JavaScript multiply by the inverse of the bottom instead, which is the bottom to the power `10^9 + 5`. Python builds the exact number first and reduces it afterwards.

### Cost

Trial division tries at most √k numbers, which is 100 here. A product up to 10,000 has at most 13 prime factors, so the choosing is a few small loops. Over `q` queries that is O(q · √k) time, and `n` no longer matters. Only a few numbers are kept, so it is O(1) space beside the answers.
