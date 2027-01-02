## Pattern

Work out once what every query needs, then look it up. Here that is the Sieve of Eratosthenes: let each prime strike out its multiples, then read two flags for each query.

## Key insight

Which numbers are prime is the same for every query. So strike out the others once, up to the largest query plus one. Each query then takes two lookups.

## Questions that lead there

1. Show `question`. Take the query 4. Which two numbers decide its answer, and what is it?
2. Now take the query 2. Is 1 prime?
3. How would you test one number, with no cleverness at all? Which is the last divisor you need to try, and why?
4. A thousand queries near a million: about how many divisions is that? What gets repeated between queries?
5. If you could write something down once and use it for every query, what would it be? How far up must it go?
6. Show `strike-out` and step until 2 makes its first strike. Why did 0 and 1 have to go by hand?
7. Step on. Did striking 6, 8 and 10 take any test?
8. Before the last step: 3 still stands. What does that tell you about 3? Which of its multiples is the first one still standing? Now step.
9. Why can the walk stop there?
10. Show `two-lookups`, then step through it. Before each step, say the answer yourself. Does the colour of `n` matter?
11. What if the code had never struck out 1? Show `one-left-green` and step through it. Which query goes wrong, and why only that one?

## Traps

- **Leaving 1 marked as prime.** Ask which prime could ever strike out 1. Let them run `one-is-prime-trap`.
- **Stopping the flags at the largest query.** Ask which number the query 12 needs above it. Let them run `example-2`. The first example can hide this: its largest query is 10, and 9 already makes the answer false.
- **Asking for one prime neighbour, not both.** Ask what the answer for 10 should be, when 11 is prime and 9 is not. Let them run `example-1`.
- **Testing the query itself.** Ask whether 3 being prime makes the answer for 3 true. Let them run `all-no`.

## Prerequisites

- What a prime, a divisor and a multiple are.
- A list of flags, one for each number.
- Square roots, to know where a divisor test may stop.
