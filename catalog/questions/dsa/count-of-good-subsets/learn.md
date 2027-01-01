## Pattern

Bitmask dynamic programming: one count for each set of primes used, filled one value at a time.

## Key insight

Subsets that use the same primes can be extended by the same later numbers. So count them together, in one box for each set of primes. With ten primes up to 30 there are only 1,024 boxes.

## Questions that lead there

1. Show `question`. Why does the second subset fail?
2. How would you count the good subsets with no cleverness at all? Show `choices`, then step through it.
3. Why can a branch stop as soon as a prime repeats?
4. Look at the two orange boxes. They came from different positions. Why do they give the same count?
5. So what do you need to remember about the numbers picked so far?
6. How many primes are there up to 30, and how many sets can they make?
7. Show `by-primes` before its first step. A 3 arrives. Which boxes can it join?
8. There are two 2s in the list. How does that change the number added?
9. What happens when a 4 arrives? Step to it and check.
10. Which box must stay out of the total, and why?
11. What does each 1 do to the answer?

## Traps

- **Merging equal values.** Ask: "Do two 2s at different positions make one subset or two?" Let them run `twin-twos`.
- **Keeping only which primes divide a value.** Then 12 looks the same as 6. Ask what 12 is made of, and let them run `square-only`.
- **Counting the box with no primes.** Ask what the product of no numbers is. Let them run `ones-only`.
- **Forgetting the 1s, or counting them like a prime.** Ask what taking a 1 does to the product. Let them run `ones-around`.

## Prerequisites

- Breaking a small number into primes.
- Bits as a set: "and" to test for a shared member, "or" to join two sets.
- Building up a count one item at a time.
