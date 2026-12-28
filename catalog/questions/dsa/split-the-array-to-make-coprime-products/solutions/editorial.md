## Multiply both sides and compare the gcd

A cut is good or bad because of two huge products, and we don't know where the first good one is.

The direct way is to build both products at every cut. Multiply everything once to get the total. Walk the cuts from left to right and grow the left product by one value each time. The right product is the total divided by the left one.

Then compare the two. Their gcd (greatest common divisor) is the largest number that divides both. If it is 1, the cut is good. The picture below runs this on `nums = [10, 9, 4, 3, 7, 49]`.

<figure data-figure="try-each-cut"></figure>

It is correct, because it checks exactly what the question asks, in order. The trouble is the size of the numbers. With 10,000 values of up to a million, the products have as many as 60,000 digits. Every step along the list has to work through all those digits again. That is at least O(n² log M) time, where M is the largest value, and O(n log M) space.

## Mark the cuts each prime blocks

Look at the shared factors in that picture: 2, then 6, then 3. They are all built from the primes 2 and 3. Two numbers share a factor above 1 only when some prime divides both.

And a prime divides a product only when it divides one of the values multiplied. So we never need the products. We only need to know where each prime occurs.

The picture below breaks each value into its primes. For each prime it keeps two indices: the first value it divides and the last.

<figure data-figure="first-and-last"></figure>

Now take one prime and ask which cuts it spoils. A cut between its first and last value leaves the prime on both sides. Any other cut leaves all of it on one side. So each prime blocks one unbroken stretch of cuts, from its first index up to the one before its last.

Painting every cut of every stretch could be slow, because stretches can be long. So write only two changes for each prime: add 1 where its stretch starts, and take 1 off just after it ends. The picture below does that, one prime at a time.

<figure data-figure="block-cuts"></figure>

A list of changes like this is called a difference array. A running count along it gives the number of primes that block each cut. The first cut with a count of 0 is the answer.

<figure data-figure="first-open-cut"></figure>

### Why it's correct

A cut with a count above 0 has some prime on both sides, so both products can be divided by it. A cut with a count of 0 has every prime on one side only, so the gcd is 1. We check the cuts from the left, so the first 0 is the smallest index. If none is found, the answer is -1.

### The cut after the last value

The stretch must stop before the cut after the prime's last value. That cut has none of the prime on its right. The picture below blocks it anyway, on `nums = [2, 2, 3]`.

<figure data-figure="one-cut-too-far"></figure>

### Cost

To find the primes of a value, try each prime while its square is no larger than what is left. Whatever remains above 1 is a prime itself. That is at most 168 primes per value, since none above 1,000 is needed for values up to a million. So the time is O(n √M), a safe upper limit. The list of those 168 primes is built once, at the same small cost for any input. The marks add one step for each prime found, and the walk one for each cut.

One value has at most log₂ M different primes, so the first and last places take O(n log M) space. The Java and C++ versions keep them in two arrays indexed by the prime instead, each with a fixed million places. They also scan those places once to write the marks.
