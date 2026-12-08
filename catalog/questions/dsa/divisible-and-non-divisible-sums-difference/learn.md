## Pattern

Two running totals split by a simple test, then combined. Often the totals can be counted without a loop.

## Key insight

The non-divisible sum is the total minus the divisible sum. So the answer is the total minus twice the divisible sum, and only the divisible sum needs real work.

## Questions that lead there

1. Work `n = 4`, `m = 2` by hand. Which numbers are in each group?
2. If you knew the total from 1 to `n`, how could you get the first group from the second?
3. Which numbers does `m` divide? Is there a pattern in them?
4. How many of them are there, and what do they add up to?
5. What happens when `m` is 1? Does your formula still hold?

## Traps

- **Stopping one short.** A loop that ends before the top of the range misses the last number. Ask whether that number is in the range. Let them run `two-by-two`.
- **Keeping only the largest multiple.** Ask how many multiples of 2 there are up to 6. Let them run `last-multiple-trap`.
- **Forgetting that 1 divides everything.** Ask what the answer should be when every number is divisible. Let them run `every-number-divisible`.

## Prerequisites

- Loops and the modulo operator.
- Adding a run of consecutive numbers, at least in small cases.
