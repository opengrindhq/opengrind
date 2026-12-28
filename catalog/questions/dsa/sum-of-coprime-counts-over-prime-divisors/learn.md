## Pattern

A sieve that builds a value for every number at once: each prime visits its multiples, instead of each number looking for its primes.

## Key insight

Each prime of x takes one in p of the numbers still standing from 1 to x, whatever earlier primes took. So one pass over the primes gives every count, and c(x) is that count plus one, for the number x + 1.

## Questions that lead there

1. Show `question`. Why is 3 white in the first row and green in the second?
2. How would you fill the whole list by following the definition? Show `by-definition`, then step through it.
3. Which values of x came up more than once? What does that suggest?
4. Take x = 12. Which numbers can share a factor with it, and which primes decide that? Show `prime-shares` at its first stage.
5. How many of the six numbers left are multiples of 3? Why isn't it 4? Let them guess, then show the next stage.
6. Does 13 share a factor with 12? Could x + 1 ever share one with x? Show the last stage.
7. How could one prime update the count of every x it divides? Show `every-count`, then step through it.
8. When we reach 4, how do we know it isn't prime without testing it?
9. The counts are ready. Which sums does the prime 2 add to? Show `hand-out`, then step through it.
10. Why does 4 get one addition and 6 get two?

## Traps

- **Forgetting x + 1.** It always shares no factor with x, so each count needs one more. Let them run `two`: the answer ends in 2, and this code ends in 1.
- **Counting a prime again each time it divides m.** Let them run `repeated-prime-trap`: the answer ends in 2, and this code ends in 4.
- **Handing out counts before every prime has taken its share.** Ask what the count for 3 is while the prime 2 is still at work. Let them run `example-2`: the answer ends in 5, and this code ends in 6.
- **Taking the share from x, not from what still stands.** Numbers with two primes lose too much. Let them run `twelve`: the answer ends in 6, and this code ends in 5.

## Prerequisites

- What a prime is, and that every number above 1 splits into primes.
- The greatest common divisor of two numbers.
- Finding the primes up to n by crossing out multiples.
