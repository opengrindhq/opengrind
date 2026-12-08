## Pattern

Connected groups in a graph whose edges come from a shared property, where the property is easier to join on than the pairs themselves.

## Key insight

Two numbers share a factor above 1 exactly when they share a prime. So instead of joining numbers pairwise, join each number to each of its primes. Numbers that are linked through a chain of shared primes end up under one root. The answer is the largest count of given numbers under a single root.

## Questions that lead there

1. Write the pairwise rule as a graph. How many edge checks does it take for 20,000 numbers?
2. When do two numbers share a factor above 1? Can you say it using primes only?
3. If 6 shares a prime with 10, and 10 shares one with 15, must 6 and 15 be in one group? Why?
4. Where could a prime sit in the structure, so that every number with that prime reaches it?
5. How do you count the numbers in each group without counting the primes?

## Traps

- **Counting numbers by one shared prime.** Ask what happens when a group is a chain, with no single prime shared by all. Let them run `chain-of-four`.
- **Linking each number only to its smallest prime.** Ask whether two numbers can share a prime that is not their smallest. Let them run `smallest-factor-trap`.
- **Forgetting the number 1.** Ask what 1 links to, and how many numbers its group holds when it is the only number. Let them run `just-one`.

## Prerequisites

- Greatest common divisor and prime factorisation.
- A sieve for smallest prime factors up to a fixed limit.
- Grouping items under a shared root that can be merged.
