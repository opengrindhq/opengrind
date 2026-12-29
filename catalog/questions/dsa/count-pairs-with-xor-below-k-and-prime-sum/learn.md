## Pattern

Work out every possible answer to a repeated question once, then check every pair with a lookup.

## Key insight

There are about 2 million pairs, but only 2,001 possible sums. So decide which sums are prime once, and each pair costs one XOR and one lookup.

## Questions that lead there

1. Show `question`. What two things must be true before a pair counts?
2. Take 1 and 2. What is their XOR, and what is their sum? Does the pair count?
3. How would you make sure every pair of positions is visited once, and only once?
4. How do you test one sum for being prime? How far do the divisors need to go?
5. Show `divide`, then step through it. What happens when the sum 13 comes up the second time?
6. With 2,000 numbers, how many pairs are there? How many different sums can they have?
7. So what could you work out before looking at any pair?
8. How would you find all the primes up to a limit without dividing? Show `cross-out`, then step through it.
9. Why does crossing out for 3 start at 9 and not at 6?
10. Show `lookup`, then step through it. What does each pair cost now?

## Traps

- **Letting an XOR equal to k through.** Ask: "Is 5 less than 5?" Let them run `xor-equals-k`, where the wrong comparison returns 1, not 0.
- **Leaving 1 marked as prime.** Nothing crosses out 1, so it needs its own line. Let them run `value-limits`, where 1 + 0 is then counted twice and the answer comes out as 4, not 2.
- **A table that stops at the largest value.** Two values of up to 1,000 can add up to 2,000. Let them run `wide-gaps`, where the sum 1,999 falls outside a table that ends at 1,000.
- **Starting the second loop from the beginning.** Pairs are then met twice, and a number is paired with itself. Let them run `min-pair-yes`, which then returns 4, not 1.
- **Skipping equal values.** Two positions with the same value are still a pair. `min-pair-yes` has two 1s, and their sum is 2, a prime.
- **Leaving out the brackets round the XOR.** In C++ and JavaScript the comparison is then worked out first. Let them run `mixed-typical`, which returns 11, not 8.

## Prerequisites

- Two nested loops over a list.
- XOR of two integers: a 1 in each binary place where they differ.
- What a prime number is, and testing one by division.
