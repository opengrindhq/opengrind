## Pattern

Union-find where items are linked by something they share. Join each item to the thing shared, not to the other items. Then check that one group holds everything.

## Key insight

Two values share a factor above 1 exactly when they share a prime. So join each value to each of its primes, and never test a pair. Values with the same prime meet there, and a value with two primes can join two groups into one.

## Questions that lead there

1. Show `question`. Which values can reach each other, and which are cut off?
2. In `[10, 21, 14]`, 10 and 21 share no factor above 1. Can 10 still reach 21?
3. How would you check the whole list with no cleverness at all? Show `walk`, then step through it.
4. Why is it enough to walk from the first value only?
5. How many pairs do 100,000 values make, and what does each test cost?
6. If two values share a factor such as 4 or 6, what smaller thing must they also share?
7. So where could all the values that have a 7 meet, without a test between them? Show `meet`, then step through it.
8. Stop where 14 is joined to its second prime. What happened to 10 and 21?
9. How do you store these groups in code? Show `roots`, then step through it. Ask why the root moves and not the value.
10. How do you read the answer from the roots? Show `cut-off`, then step through it.
11. Would one join per value, to its smallest prime, be enough? Show `smallest-only`, and ask which join is missing.
12. How do you get the primes of 100,000 values quickly?

## Traps

- **Testing only against the first value.** Ask whether 21 must link to 10 itself, or can go through 14. Let them run `chain-through-middle`.
- **Trusting that no 1 means one group.** Ask which values 9 can reach when none of them is 1. Let them run `isolated-nine`.
- **Joining only the smallest prime.** Ask which prime 77 and 14 share, and whether 14 was ever joined to it. Let them run `second-prime-link`.
- **Letting two 1s look like one group.** They have the same root, but 1 has no factor above 1 to share. Let them run `ones-pair`.
- **Checking for a 1 before checking the length.** A single 1 has no other value to reach, so the answer is true. Let them run `example-3`.

## Prerequisites

- Greatest common divisor, and splitting a number into primes.
- A sieve, which marks the multiples of each prime.
- Groups kept with parents and roots.
