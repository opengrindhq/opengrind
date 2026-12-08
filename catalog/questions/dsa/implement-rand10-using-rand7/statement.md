A helper `rand7()` returns a whole number from 1 to 7, and each of the seven values is equally likely. It is the only source of randomness you may use. Do not use any built-in random number generator.

Write a class `Solution` with a method `rand10()` that returns a whole number from 1 to 10. Every value from 1 to 10 must be equally likely. You may call `rand7()` as many times as you need, but you may not call anything else that makes random choices.

Each test gives `Solution` a seed for `rand7()`, then calls `rand10()` a number of times. The answers are checked for range and, over long runs, for an even spread.

## Constraints

- The number of calls to `rand10()` in one test is between 1 and 10^5.
- Each answer is a whole number from 1 to 10.
- Over a long run, each value from 1 to 10 should come up about one tenth of the time.
