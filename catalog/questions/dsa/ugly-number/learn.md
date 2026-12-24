## Pattern

Take out the prime factors you are allowed to have, then look at what is left.

## Key insight

Dividing by a prime removes one copy of it and leaves the others alone. So take out every 2, every 3 and every 5. An ugly number ends at 1. Anything larger holds a prime that isn't allowed.

## Questions that lead there

1. Show `question`. Which primes make 30? Is every one of them allowed?
2. If you only had the number and not its primes, how would you look for a forbidden one? Show `try-divisors`, then step through it.
3. For a large prime, how many divisors is that? When can the search stop? Show `last-prime`, then step through it.
4. The answer is only yes or no. Do you need to know which forbidden prime is in there?
5. You don't know the forbidden primes. Which primes do you know?
6. Divide 30 by 2. Which of its primes are still there afterwards?
7. So what is left of 30 once every 2, 3 and 5 is out? Show `down-to-one`, then step through it.
8. Now try 84. How many times do you divide by 2, and what is left at the end? Show `left-over`, then step through it.
9. What does your loop do with zero?

## Traps

- **Forgetting one allowed prime.** Ask: "Which three primes may an ugly number have?" Let them run `ten-itself`.
- **Dividing by each prime only once.** Ask: "What is left of 12 after one division by 2 and one by 3?" Let them run `twelve-itself`.
- **Dropping the minus sign.** Ask: "Is a negative number ever ugly?" If they take the absolute value first, let them run `minus-ten`.
- **No check for zero.** Ask: "What is 0 divided by 2, and does it go evenly?" The loop never ends. Let them run `zero-input`.

## Prerequisites

- Integer division and remainders.
- What a prime number is, and what a prime factor is.
