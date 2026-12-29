## Pattern

Counting by splitting into independent groups. Find which items can go where, count each group's orderings, and multiply.

## Key insight

There are as many prime positions as prime numbers, so the primes fill every prime position. The other numbers fill the rest. Each group can be ordered freely, so the answer is one factorial times the other.

## Questions that lead there

1. Show `question`. Why doesn't the second row count?
2. How would you count with no cleverness at all? Show `every-ordering`, then step through it.
3. Which numbers changed places in the rows that counted? Which number never moved?
4. How many orderings would that test for 10 numbers? For 100?
5. With `n = 7`, how many numbers are prime, and how many positions? Show `two-groups`, then step through it.
6. If the primes need all the blue positions, where can 1, 4 and 6 go?
7. How many primes can the first prime position choose from? And the next one, once that is filled?
8. For one ordering of the primes, how many orderings do the other numbers have? So do we add or multiply?
9. Show `choices` and step through it. What is each product counting?
10. How big is the count for `n = 20`? What has to happen after each multiplication?

## Traps

- **Counting 1 as a prime.** Ask: "What is the smallest prime?" Let them run `two`.
- **Ordering only the primes.** Ask: "Can 1 and 4 change places?" Let them run `six`.
- **Using all n numbers for the second factorial.** Ask: "How many numbers are left once the primes are placed?" Let them run `two`.
- **Taking no remainder.** Ask: "How many digits does the product have for 20 numbers?" Let them run `twenty`.

## Prerequisites

- Testing whether a number is prime by trying divisors.
- What a factorial is, and that it counts the orderings of a group.
- What a remainder is, and that you can take it after each multiplication.
