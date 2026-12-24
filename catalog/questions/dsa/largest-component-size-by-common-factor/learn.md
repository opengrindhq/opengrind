## Pattern

Union-find where items are linked by something they share. Join each item to the thing shared, not to the other items.

## Key insight

Two numbers share a factor above 1 exactly when they share a prime. So link each number to each of its primes, and never compare two numbers. Numbers with the same prime meet there, and a number with two primes ties two groups together.

## Questions that lead there

1. Show `question`. 4 and 15 share no factor above 1. Why are they in the same group?
2. How would you find the groups with no cleverness at all? Show `every-pair`, then step through it.
3. What does each arrow in it mean, and which number stands for a group?
4. How many pairs is that for 20,000 numbers? How many of those tests find nothing?
5. If two numbers share a factor such as 4 or 6, what smaller thing must they also share?
6. So where could all the numbers that have a 3 meet, without comparing them? Show `meet`, then step through it.
7. Stop where 6 is linked to its second prime. What happened to 4 and 15?
8. How do you store these groups in code? Show `join`, then step through it. Ask why one arrow is enough to move a whole group.
9. Would one link per number, to its smallest prime, be enough? Show `smallest-only`, then step through it.
10. How do you get the primes of 20,000 numbers quickly?
11. When you count a group at the end, what must you leave out?

## Traps

- **Linking each number only to its smallest prime.** Ask which prime 6 and 15 share, and whether 6 was ever linked to it. Let them run `smallest-factor-trap`.
- **Counting the numbers that share one prime.** Ask what happens in a chain, where no single prime is in every number. Let them run `chain-of-four`.
- **Counting the primes as members.** A prime that isn't in the list is only a meeting place. Let them run `example-4`.
- **Skipping the number 1 when counting.** It has no primes, but it is still a group of one. Let them run `just-one`.

## Prerequisites

- Greatest common divisor, and splitting a number into primes.
- A sieve, which marks the multiples of each prime.
- Groups kept with parents and roots.
