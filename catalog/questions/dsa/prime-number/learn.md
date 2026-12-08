## Pattern

Checking whether a number has any divisor other than 1 and itself, by testing candidate divisors one at a time and stopping early.

## Key insight

Every divisor pairs with a partner whose product is the number. One member of each pair is at most the square root, so once the candidates pass that point, every divisor has already been seen in its pair. Stop at the first divisor found.

## Questions that lead there

1. What does 12 divide by? List its divisors in pairs that multiply to 12.
2. Which member of each pair is the smaller one?
3. If you test a candidate and it divides, what must its partner be?
4. When does the partner become smaller than the candidate?
5. So how far up do you really need to check?

## Traps

- **Calling odd numbers prime.** Ask what the odd number nine divides into. Let them run `nine`.
- **Stopping one short of the limit.** Ask what happens when the candidate times itself equals the number. Let them run `four`.
- **Rejecting the even prime.** Ask what the only even prime is. Let them run `two`.
- **Calling 0 and 1 prime.** Ask how many divisors each one has. Let them run `zero`.

## Prerequisites

- Integer division and remainders.
- Loops with an early return.
