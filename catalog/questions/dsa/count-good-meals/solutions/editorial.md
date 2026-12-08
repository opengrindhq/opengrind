## Check every pair

Take every pair of different dishes, add their scores, and check whether the sum is a power of two. A power of two has exactly one bit set, so `s & (s - 1) == 0`, with `s > 0` to rule out zero. Count the good pairs and take the result modulo 10^9 + 7. This is correct, but with 100,000 dishes there are about five billion pairs, so it is O(n^2) time with O(1) extra space.

## Look up the partners seen so far

Go through the dishes in order and keep a count of each score seen so far. Scores are at most 2^20, so any sum is at most 2^21. For a dish with score `v`, a partner that makes the sum `p` must have score `p - v`, for each of the 22 powers `p` from 1 to 2^21. Add up how many earlier dishes have each partner score. Then record the dish, so it does not pair with itself.

Each dish takes 22 lookups in a hash map, so the time is O(n log C), where C is the largest score, and the space is O(n) for the map. The counts can pass the modulus, so take the result modulo 10^9 + 7 at the end.

Walkthrough on `deliciousness = [0, 1, 1, 0]`. Only the powers 1 and 2 matter here, since the other partners are not in the table yet.

- Dish 0 (score 0): the table is empty, so it adds nothing. Record one 0.
- Dish 1 (score 1): partner 0 makes 1, and the table holds one 0. Add 1. Record one 1.
- Dish 2 (score 1): partner 0 makes 1, adding 1. Partner 1 makes 2, and the table holds one 1, adding 1. Record a second 1.
- Dish 3 (score 0): partner 1 makes 1, and the table holds two 1s, adding 2. Nothing else matches.

The running total is 0, then 1, then 3, then 5. The answer is 5.
