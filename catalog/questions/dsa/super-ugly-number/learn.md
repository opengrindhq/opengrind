## Pattern

Merging several sorted streams, where each stream is the sequence of multiples of one prime.

## Key insight

Every super ugly number after 1 is a smaller one times a prime. So the next one is the smallest of the next candidates, one per prime. Each prime only has to remember which earlier number it will multiply next.

## Questions that lead there

1. Which numbers can follow 1? Which can follow 2?
2. For one prime, if you know the sequence so far, what is the next multiple of that prime you could add?
3. Can you find the smallest of those next multiples without checking every prime from scratch each time?
4. When two primes produce the same value, how many times should it appear in the sequence?
5. How many steps do you need, and how much work does each step cost?

## Traps

- **Listing a product twice.** Ask: "6 is 2 times 3 and also 3 times 2. How many times should 6 appear?" Let them run `dupes-trap`.
- **Moving only one stream.** Ask: "When one prime moves on, what about the other prime that gave the same value?" Let them run `pair-trap`.

## Prerequisites

- Multiples and prime factors.
- A heap for repeatedly taking the smallest value.
