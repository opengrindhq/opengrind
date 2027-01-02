## Work out every amount up to k

Many different sums make `k`, and we don't know which is shortest. But every sum has a last number.

Say the last number added is 5. Then the numbers before it make `k - 5`, and they should do it in as few as possible. So if we knew the answer for every smaller amount, we could try each last number and keep the best.

Give each amount from 0 to `k` a box for its answer. Box 0 holds 0, because making nothing takes no numbers. Then fill the boxes from left to right, so the boxes we look back at are always ready.

The picture below does this for `k = 12`. Watch the tinted boxes: the new box gets the smallest of them, plus one.

<figure data-figure="every-amount"></figure>

Building answers from smaller answers like this is called dynamic programming. It is correct, because every possible last number is tried.

There are `k` boxes, and each tries about log k Fibonacci numbers. That is O(k log k) time and O(k) space. When `k` is a billion, that is far too slow. Most of those boxes can't matter, so we want to know which last number to trust.

## Take the largest Fibonacci number that fits

Any sum can be tidied with two swaps, and neither one makes it longer. The picture below shows both on one way to make 12.

- **Neighbours join.** Two neighbours in the sequence, such as 5 and 3, add up to the next number, 8.
- **Repeats move apart.** Two 2s become 3 and 1, and two 5s become 8 and 2. Two 1s simply become one 2.

Each swap makes the sum shorter, or keeps its length and spreads two equal numbers apart. That can't go on forever. So some shortest sum has no neighbours and no repeats.

<figure data-figure="swaps"></figure>

The last strip shows why this helps. Without neighbours or repeats, the numbers below 8 reach only 5 + 2 = 7. The same happens below every Fibonacci number: the total always falls one short of it.

So that shortest sum can't leave out the largest number that fits, because the smaller ones would never reach `k`. Take it, subtract it, and the same argument holds for what is left.

Always taking the biggest piece that fits is called a greedy algorithm. The picture below runs it in the same row of boxes. Watch the crossed-out boxes: these are the answers we never need.

<figure data-figure="largest-first"></figure>

The boxes took twelve steps to fill. Here three steps reach zero, with 8 + 3 + 1.

### The trap

A number that exactly equals what is left must count as fitting. If you only take numbers strictly below it, `k = 3` becomes 2 + 1 and returns 2. The answer is 1, because 3 is itself a Fibonacci number.

This rule also depends on the numbers. With coins 1, 3 and 4, taking the largest first makes 6 as 4 + 1 + 1, but 3 + 3 is shorter. The two swaps are what make it safe here.

### Cost

Fibonacci numbers grow by about 1.6 times at each place, so only 43 of them are at most a billion. Building the list takes O(log k) time. The index then only moves down the list, so taking the numbers is O(log k) too. The list takes O(log k) space.
