## Pattern

Count divisors by their factors of two: two remainders replace the whole list of divisors.

## Key insight

Every even divisor is an odd divisor doubled once or more. Each doubling that fits adds as many even divisors as there are odd ones, so the groups match only when exactly one doubling fits.

## Questions that lead there

1. Show `question`. Which group does each divisor of 18 go in?
2. How would you find all the divisors of one number with no cleverness at all?
3. If 2 divides 18, which other divisor do you get for free? Show `in-pairs`, then step through it.
4. Why is it safe to stop once low × low is past the number?
5. About how many tests is that for 100,000 numbers near a billion?
6. Write the odd divisors of 18 in a row. Show `doublings` at its first stage. What happens when you double each one?
7. Show the next stage. How does the length of the new row compare with the odd row?
8. Can you double again for 18? And for 12? Show the last stage.
9. So how many doublings make the two groups equal? Which two divisions tell you that?
10. Show `two-checks`, then step through it. What does each remainder say about the upper grid?

## Traps

- **Every even number returns true.** Ask how many even divisors 4 has. Let them run `four-alone`.
- **Only ruling out multiples of 4.** Ask what an odd number has in its even group. Let them run `one-one`.
- **Stopping before the root when finding pairs.** 4 loses its divisor 2, and the groups look equal. Let them run `four-alone`.
- **Adding low and forgetting its partner.** For 2, the partner is the only even divisor. Let them run `one-two`.

## Prerequisites

- Remainders with `%`, and what a divisor is.
- A loop over a list that builds a list of answers.
