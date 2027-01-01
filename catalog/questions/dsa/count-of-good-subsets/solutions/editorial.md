## Take or skip each number

One prime used twice spoils a subset. So whether a number can join depends on everything picked before it.

The plain way is to try every subset. Go through the array and, for each number, either take it or skip it. Carry the product along. When the product repeats a prime, stop: no later number can take that prime back out. At the end, count the choice if its product is above 1.

The picture below runs this on `[2, 2, 5]`. Each line down is one choice. The number after an arrow is how many good subsets that branch ends in.

<figure data-figure="choices"></figure>

It is correct, because every choice of positions is one path down. But each number can double the paths, so this is O(2^n) time. It uses O(n) space for the calls waiting on each other. With 100,000 numbers it never finishes.

The picture also shows the waste. The two orange 2s came from different positions. Yet what can be added to them is the same, so their counts are the same.

## Count by the set of primes used

Two subsets that use the same primes can be extended by exactly the same later numbers. So we don't need the subsets themselves. We only need how many there are for each set of primes.

There are few such sets. Values go up to 30, and there are ten primes up to 30: 2, 3, 5, 7, 11, 13, 17, 19, 23 and 29. Each is used or not, so there are 2^10 = 1,024 sets. Keep one count for each.

Now bring in the values from 2 to 30, one value at a time:

- **A value that holds a prime twice** is skipped. These are the multiples of 4, 9 and 25, such as 12 = 2 × 2 × 3.
- **Any other value** joins every set that shares no prime with it. A good subset takes at most one copy of a value, and any of the copies will do. So the ways grow by the old count times the number of copies.

The picture below runs this on `[2, 3, 2, 4, 6, 1]`, where only the primes 2 and 3 appear. The code does the same with all ten primes. Watch the box for "2 and 3": it fills from a 2 with a 3, and later from a 6 alone.

<figure data-figure="by-primes"></figure>

Each 1 is left until the end. It changes no product, so every good subset can have it or not. Each 1 doubles the answer.

In code, a set of primes is one integer with a bit for each prime, called a bit mask. Two sets share a prime when `used & m` is not 0. Joining them is `used | m`. Filling a table over such masks is called bitmask dynamic programming.

### Why it's correct

Every subset without a repeated prime is counted once, in the box of the primes it uses. Bringing the values in one at a time gives each subset a single order, so none is counted twice. A box that takes a value always holds that value's primes afterwards. So the same value can't join it again in the same pass.

Two near-misses are common. Merging equal values first loses subsets: on `[2, 2, 5]` it returns 3, but the answer is 5. Adding in the box with no primes counts the empty subset: on `[1, 1, 1]` it returns 8, but the answer is 0.

### Cost

Counting the values reads the array once. Then at most 29 values each look at 1,024 boxes, about 30,000 steps. That is O(n + 30 × 2^10) time. The table takes O(2^10) space, whatever the length of the array.
