## Pattern

A sieve that counts the distinct primes of every number, then prefix counts so a range is one subtraction.

## Key insight

A number's count of primes doesn't depend on the query. Work out every count once, keep running totals for each N, and a range is the total at B minus the total at A - 1.

## Questions that lead there

1. Show `question`. Which of these numbers have exactly one different prime? What about 8, and 1?
2. How would you count the different primes of 12 by hand? Show `divide-out`, then step through it.
3. At the last step, why is the 3 that is left a prime?
4. Two queries have ranges that overlap. Show `same-again`, then step through it. What is being done twice?
5. Does the count for 6 ever depend on which query asks?
6. You want the counts for all the numbers together. What could the prime 2 do for every number it divides? Show `reach`, then step through it.
7. Going up from 2, how do you know a number is prime without testing it?
8. Each range is still walked number by number. What could you write down along the way for N = 1? Show `running-total`, then step through it.
9. That answers ranges that start at 1. What do you take away when a range starts at 4? Show `subtract`, then step through it.
10. Why is it the total at 3 and not the total at 4?

## Traps

- **Counting the same prime again.** Ask how many different primes divide 8. Let them run `repeated-prime-trap`.
- **Forgetting the prime that is left.** Ask what is left of 12 after dividing out the 2s. Let them run `single-composite`.
- **Taking away the total at A.** Ask which numbers that total covers. Let them run `single-prime`.
- **Starting the additions at twice the prime.** Then a prime never counts itself. Let them run `single-prime`.
- **Adding for every number, not only primes.** Ask what 4 would add to 8. Let them run `repeated-prime-trap`.

## Prerequisites

- What a prime is, and dividing a number into primes.
- Loops that step through the multiples of a number.
- Running totals over a list.
