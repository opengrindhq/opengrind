## Pattern

Precompute two yes-or-no lists over the whole range, then count the overlap. The Sieve of Eratosthenes fills one list. Going through the pairs fills the other.

## Key insight

Don't ask each number whether it is prime or whether a pair makes it. Let each prime strike out its multiples, and let each pair mark its total. Fourth powers grow so fast that only a few pairs fit.

## Questions that lead there

1. Show `question`. Which numbers can you make from one square and one fourth power? Which of those are prime?
2. How would you test one number, with no cleverness at all? What are the two questions you ask it?
3. A prime near 500,000 needs about 700 divisions. What does that mean for the whole range?
4. Once you know 2 is prime, what do you know about every later even number?
5. Show `strike-out`, then step through it. Why does 4 strike nothing? Why can the walk stop there?
6. Now the sums. How large can B get when `n` is 500,000? And A? So about how many pairs are there?
7. Show `mark-sums` and step along the first row of pairs. Why is there no need to try a larger B after a total passes `n`?
8. Which number do two pairs make? What does the second mark change?
9. You have both lists. What is left to do? Show `in-both`, then step through it.

## Traps

- **Counting pairs instead of primes.** Two pairs make 17, so a count that grows with each pair is one too high. Let them run `example-1`.
- **Leaving out n itself.** Ask whether a prime equal to n counts. Let them run `boundary-17`.
- **Trying only B = 1.** The first example still passes, so it looks right. Ask which pair makes 41, then let them run `boundary-41`.

## Prerequisites

- What a prime, a multiple and a square root are.
- An array of flags, one for each number.
- Two nested loops, with an early stop in the inner one.
