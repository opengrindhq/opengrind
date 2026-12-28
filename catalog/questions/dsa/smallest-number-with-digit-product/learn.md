## Pattern

A greedy choice with a trade behind it: take the largest digit that divides, because any answer without it can be traded for a smaller one.

## Key insight

The smallest number has the fewest digits, and then the smallest digit in front. Big digits give both, so divide by 9 first, then 8, and so on down to 2.

## Questions that lead there

1. Show `question`. The number shown works. How would you check that, and can you find a smaller one?
2. Which digits could ever be in the answer? What does a 1 add?
3. What if we keep taking the smallest digit that divides? Show `small-first`, then step through it. The product is right, so what went wrong?
4. Show `ways`, only the first stage. Which rows lose at once, just by their length?
5. Two rows are left with the same length. Why does the one with the bigger digit win?
6. So which digit should we try first, and which next? Show `from-nine`, then step through it.
7. At any step, what do the digits taken and the number left multiply to?
8. The digits came out biggest first. What must we do before joining them?
9. What if we reach the end and something is still left? Show `leftover`, then step through it.
10. For `n = 1`, what does the loop take? What should we return?

## Traps

- **Taking small digits first, or splitting into primes.** The product is right but the number is too long. Let them run `nine-times-four`: they get 2233, not 49.
- **Joining the digits in the order they were taken.** Biggest first gives 83 on `example-1`, not 38.
- **Taking each digit only once.** On `nines` one 9 and one 3 still leave 27. The code returns 0, not 999. A digit must be tried again until it stops dividing.
- **Forgetting the number left at the end.** Ask what the loop does with an 11. On `example-4` the code returns 55, not 0.
- **Missing the input 1.** The loop takes nothing, so the code returns 0 on `example-3`, not 1.
- **Building the answer in 32 bits.** On `two-to-the-29` the value wraps around to a wrong positive number. Use a wider type and check after each digit.

## Prerequisites

- Remainders, and dividing out a factor until it no longer divides.
- Building a number from its digits: multiply by 10, then add the next digit.
