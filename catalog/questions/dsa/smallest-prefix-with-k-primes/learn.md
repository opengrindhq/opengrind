## Pattern

Work out something once for every number, keep a running count of it, and answer each query by searching that count. The primes come from the Sieve of Eratosthenes. The running counts are prefix counts, and the search is a binary search.

## Key insight

Whether a number is prime never depends on the query, so find the primes once. Then the K-th prime from A on is the first place where the count reaches the count before A, plus K. The count never goes down, so one look at the middle rules out about half of the numbers.

## Questions that lead there

1. Show `question`. The query wants 3 primes from 4 on. Where do you stop?
2. How would you find that with no cleverness at all? Show `walk`, then step through it.
3. How many numbers could one query walk over? What if there are 100,000 queries like that?
4. Does the test of 11 ever give a different result for another query? So when could you do it?
5. Once you know 2 is prime, what do you know about 4, 6 and 8? Show `strike-out`, then step through it.
6. Why does 3 start striking at 9? Why does nothing happen at 4?
7. Suppose you know how many primes there are up to every number. How many come before 4? The query wants 3 more, so what count do you wait for?
8. Show `targets` and step to the first query. Which box is orange, and why is it the one before A?
9. Before the last query, ask: the target is 7 again. Why is the answer different this time?
10. Can the count ever go down? If the middle box is below the target, what do you know about every box before it?
11. Show `search`, then step through it. When the middle box reaches the target, why do we keep it?
12. Why does the search never land before A or after B?

## Traps

- **Taking the count at A instead of the one before it.** Ask whether a prime A counts for its own query. Let them run `prime-at-start`: the answer is 3, but this gives -1.
- **Not checking B.** Ask what the search returns when the count never reaches the target. Let them run `short-of-primes`: the answer is -1, but the search runs off the end and gives 11.
- **Stopping at any box equal to the target.** Ask whether two boxes can hold the same count. Let them run `example-1`: 11 and 12 both have the count 5, and the middle lands on 12 first.
- **Counting 1 as a prime.** Ask what the smallest prime is. Let them run `no-prime-at-all`.
- **Walking for every query.** Ask how many times the same number gets tested. Let them run `full-range`.

## Prerequisites

- What a prime and a multiple are, and how to test one number.
- An array with one place for each number.
- Searching a sorted list by looking at the middle.
