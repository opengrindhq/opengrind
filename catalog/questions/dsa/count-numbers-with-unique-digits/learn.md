## Pattern

Count by structure: fix the length, count the choices at each place, then multiply.

## Key insight

Once the number of digits is fixed, the first place has 9 choices (not zero), the second also has 9 (zero is allowed now), and every place after that has one fewer than the one before, because a digit already used can't come back. The count depends only on how many places there are, not on which digits they hold.

## Questions that lead there

1. Write the brute force out loud. How many numbers is that for n = 8?
2. Start with one-digit numbers. How many are there? Does zero belong?
3. Now two-digit numbers. How many digits can the first place hold? Can it be zero?
4. Once the first digit is picked, how many digits are left for the second place?
5. What about a third place?
6. How could you add the counts for every length without listing a single number?

## Traps

- **Letting the first digit be zero.** Ask: "Is 05 a two-digit number, or is it just 5?" Let them run `two-digits`.
- **Stopping one short of the top.** Ask: "Does the loop ever reach zero? Does it reach 9 when n is 1?" Let them run `zero-only`.
- **Checking only neighbours.** Ask: "Does 121 repeat a digit?" Let them run `four-digits`.

## Prerequisites

- Multiplying counts of choices when each choice is independent of the others.
- Loops over ranges, and turning a number into its digits.
