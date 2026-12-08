## Pattern

Keep only the numbers with a property (here, being prime), then look for the best adjacent pair among them.

## Key insight

Once every number is known to be prime or not, the closest two primes must sit next to each other in the list of primes. One pass finds them.

## Questions that lead there

1. List the primes between 20 and 40. Which two are closest, and how do you know there is no closer pair?
2. For one number near a million, how many divisions does a primality test need? How many numbers are in the range?
3. Could you check every number once, and mark the multiples of each small prime as you go?
4. If two pairs have the same smallest gap, which one does the statement want?
5. Can right itself be one of the two primes?

## Traps

- **Taking the last tie.** Ask which pair the statement wants when three pairs tie. Let them run `tie-first`.
- **Leaving out the right end.** Ask whether the sieve or the scan can ever reach right. Let them run `right-end-prime`.

## Prerequisites

- Primes, and what makes a number composite.
- Marking multiples in a list of booleans.
- Comparing neighbouring items in one pass.
