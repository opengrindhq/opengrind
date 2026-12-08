## Pattern

A running total of a sequence, where the sequence has a known identity that turns the total into a single term.

## Key insight

The first Fibonacci numbers add up to one Fibonacci number minus one. fib(0) through fib(4) totals 7, and fib(6) is 8. So a range total is two terms subtracted, and a term with a huge index can be built in about 30 steps from the bits of the index.

## Questions that lead there

1. How many Fibonacci numbers would the walk have to build for a range ending near a billion?
2. Write the running totals of fib(0) through fib(k) for k from 0 to 4. Compare each total with a Fibonacci number.
3. Does the same pattern hold one step later, for the totals of every prefix?
4. If it holds for every prefix, what does the range from n to m turn into?
5. How can you get fib(m+2) without building every number before it?
6. What can you do with each bit of the index?

## Traps

- **Starting the total at zero.** Ask: "What about the numbers before position n?" Let them run `start-two-trap`.
- **Off by one on the upper term.** Ask which term the identity actually lands on. Let them run `one-only`.
- **Overflow in the doubling.** Ask how big a product of two residues can get before the modulus is applied. Let them run `wrap-small`.

## Prerequisites

- Fibonacci numbers and how fast they grow.
- Modular arithmetic: reducing after each step.
- Reading the bits of a number from the top.
