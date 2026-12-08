## Pattern

Strip out the factors you are allowed to have, then check what is left.

## Key insight

An ugly number has no prime factor outside two, three and five. So if you remove every factor of those three, a qualifying number ends at one. Any other prime left over rules it out.

## Questions that lead there

1. Take a number like 30 and list its prime factors. Which ones are allowed?
2. If you remove an allowed factor from a number, can another allowed factor still be there?
3. How many times should you remove a factor that appears more than once?
4. What is left when a qualifying number has had every allowed factor removed?

## Traps

- **Forgetting one allowed factor.** Ask: "Which prime factors does an ugly number allow?" Let them run `ten-itself`.
- **Removing a factor only once.** Ask: "What is left for twelve after you remove two, three and five once each?" Let them run `twelve-itself`.
- **Zero and negatives.** Ask whether zero or a negative number can be ugly. Let them run `minus-ten`.

## Prerequisites

- Integer division and remainder.
- What a prime number is, and what a prime factor is.
