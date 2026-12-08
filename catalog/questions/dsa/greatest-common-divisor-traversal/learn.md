## Pattern

Connectivity through a shared property. Link items that share something, then check that everything ends up in one group.

## Key insight

Two values link when they share a prime factor. Instead of linking values to each other, link each value to its prime factors. Values that share a prime then meet at that prime, and the question becomes whether everything sits in one group.

## Questions that lead there

1. How many pairs are there for 100,000 values, and what would checking each pair cost?
2. If 6 links to 10 and 10 links to 15, what can you say about 6 and 15?
3. Which values share nothing with the rest? What does a 1 do?
4. What does a pair of values that link directly have in common?
5. What if the primes were points too, and each value were joined to its primes?
6. How would you check at the end that every value is in one group?

## Traps

- **Checking only against the first value.** Ask whether every value must link to the first one, or can it link through another. Let them run `chain-through-middle`.
- **Trusting that no 1 means connected.** Ask whether 9 can reach 25 when neither is 1. Let them run `isolated-nine`.
- **Linking to only one prime.** Ask whether 77 and 14 can meet through a prime that is not the smallest of either. Let them run `second-prime-link`.
- **A list of one value.** Ask what the rule says about pairs when there are none. Let them run `lone-value`.

## Prerequisites

- Union-find, with merging and a way to find a group's representative.
- Prime factors, and a sieve that finds the smallest prime factor of each number.
- Greatest common divisor, and why a gcd above 1 means a shared factor.
