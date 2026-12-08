## Compare every pair

Give each number its own group. For every pair of numbers, compute their greatest common divisor, and if it is larger than 1, merge their groups. At the end, count the numbers in each group and return the largest count. The pair test is simple and correct, but with 20,000 numbers there are about 200 million pairs, so O(n²) gcd calls. The merges are cheap, so the total is O(n² log M) time, where M is the largest value, and O(n) space.

## Join through primes

Two numbers share a factor above 1 exactly when they share a prime. So sieve the smallest prime factor of every value up to the largest one, then give each number a link to each prime that divides it. Numbers that share a prime reach that prime node, so they end up under one root. A chain of numbers, each sharing a prime with the next, joins up the same way.

Take the first example, `[6, 10, 15, 7]`. The prime factors are 6: 2 and 3; 10: 2 and 5; 15: 3 and 5; 7: 7. Joining each number to its primes puts 6, 10, 15, 2, 3 and 5 under one root, and leaves 7 alone. The largest group holds three of the given numbers.

Counting only the given numbers, not the prime nodes, gives the answer. The number 1 has no primes, so it stays under its own root with a count of one.

The sieve costs O(M log log M) and the joins cost a near-constant amount per prime factor, so the whole method is close to linear in the size of the value range, and O(M) space.
