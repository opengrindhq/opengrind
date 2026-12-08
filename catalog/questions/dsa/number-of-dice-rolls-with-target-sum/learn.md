## Pattern

Count the ways to reach a total by adding one die at a time, where each die's result only depends on the total so far.

## Key insight

The ways to reach a total with some number of dice depend only on the ways to reach smaller totals with one fewer die. Remember one row per die count, and each total's count is a sum over a window of the row before. The window slides by one as the total goes up, so the sum can be kept running.

## Questions that lead there

1. How many ways does one die have to show each total?
2. For two dice, how would you count the ways to show a total of s?
3. Which totals on the first die could lead to s on the second?
4. How many times does the same sub-count get worked out in the plain recursion?
5. As s goes up, how does the window of earlier totals change?
6. What happens to the count when it gets huge, and where should the modulo go?

## Traps

- **Counting faces from zero.** Ask what the lowest total two dice can show is. Let them run `two-dice-eight`.
- **Leaving out the modulo.** Ask what happens to the count when it passes the modulus. Let them run `no-mod-overflow`.
- **Trying every roll.** Ask how many rolls there are for 30 dice with 30 faces. Let them run `large-max`.

## Prerequisites

- Recursion and the idea of a table of answers.
- Prefix sums over an array.
- Modular arithmetic: add, subtract and multiply, then reduce.
