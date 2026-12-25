## Pattern

Trial division: take each small factor out completely, stop early, then look at what is left.

## Key insight

Once every factor below d is out and d × d is more than what is left, a leftover above 1 can't split into two factors. So it is prime, and larger than every prime taken out before it.

## Questions that lead there

1. Show `question`. Which numbers divide 60, and which of those are prime?
2. How would you find the largest with no cleverness at all? Show `walk-down`, then step through it.
3. How long is that walk when n is a billion and the answer is 5?
4. Now start from 2. When 2 divides 60, what is left once you take it out? Which primes are still in there?
5. Can any prime still to find be larger than what is left? Show `shrink`, then step through the first two divisions.
6. Once 2 no longer divides 15, do you ever need to worry about 4, 6 or 8?
7. At d = 4, what is left is 5. If 5 split into two factors, how small could each be? Step to the end of `shrink`.
8. What if the last division leaves 1? Show `leaves-one`, then step through it.

## Traps

- **Stopping at the first prime.** Ask: "Is the first factor always the biggest one?" Let them run `trap-smallest`.
- **Forgetting the leftover.** Ask what happens to a large prime that never gets divided out. Let them run `trap-leftover`.
- **Searching only to the square root of the original number.** Ask whether the largest prime can be above that point. Let them run `trap-root`.
- **Stopping when d × d equals what is left.** Ask what the loop does with 49 if its test is "less than". Let them run `square-of-seven`.
- **The number 1.** It has no prime factor, so the answer is -1. Ask what their code returns when the loop never runs. Let them run `example-3`.

## Prerequisites

- Integer division and remainders.
- What a prime number is.
- Why a loop with a stop condition can be correct without checking every value.
