## Enumerate and test

A string of ten digits has only 55 substrings, so reading all of them is cheap. Two other things are hard. One value can turn up many times. And a value can have ten digits, which makes it slow to prove prime.

### Read every substring

Fix a start position and move the end one digit at a time. The number grows with it: the new value is the old one times 10, plus the new digit. A zero in front needs no special rule, because 0 × 10 + 2 is just 2.

Each value is then handled in one of three ways. If it is already kept, skip it. If it is prime, keep it. Otherwise, drop it. We keep the primes in a set, a collection that holds each value once and can tell quickly whether a value is in it.

The picture below runs this on `0233`. Watch the orange cells: they are values that came up before.

<figure data-figure="read-all"></figure>

At the end, sort the kept primes from largest to smallest and add the first three. If there are only one or two, add those. If there are none, the sum is 0.

### Test one value

The direct way to test a value is to try every smaller number as a divisor. For a prime with ten digits, that is billions of tries.

But divisors come in pairs that multiply to the value: 3 × 11 = 33. If both were above the square root, their product would be more than the value. So the smaller one is never above the root. Once `d × d` is more than the value, we can stop.

The picture below tests 23. Watch the orange numbers, which are never tried.

<figure data-figure="stop-early"></figure>

Trying small divisors in turn like this is called trial division.

### Why it's correct

Every substring has one start and one end, so the two loops read each of them once. The set holds each prime value once, however many substrings read as it. So the three largest in the set are the three largest different primes.

The divisor search is safe too. Suppose no number from 2 up to the root divides the value. Then no larger number does either, except the value itself, because its partner would be one of those already tried. Values below 2 are turned away first, because the search finds no divisor for 1 and would call it prime.

### The trap: 02 and 2

Remembering each substring's text, instead of its value, looks like the same idea. The picture below runs that on `023`.

<figure data-figure="kept-as-text"></figure>

Keeping every prime in a plain list goes wrong in a similar way. On `77` it adds 7 twice and returns 14, but the answer is 7.

### Cost

With `n` digits there are `n(n + 1) / 2` substrings. Testing a value takes at most about √V tries, where V is the largest value. So the time is O(n² × √V). For ten digits, √V is 100,000. Most substrings are much shorter, so all 55 tests together take about 214,000 tries at most.

The set holds at most one value for each substring, so the space is O(n²).
