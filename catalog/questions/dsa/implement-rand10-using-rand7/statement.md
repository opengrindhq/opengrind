You are given a function `rand7()` that returns a random integer from 1 to 7. Each of the seven values is equally likely.

Write a class `Solution` with a method `rand10()` that returns a random integer from 1 to 10. Each of the ten values must be equally likely.

<figure data-figure="question"></figure>

You may call `rand7()` as many times as you need. It is your only source of randomness: do not use a built-in random number generator.

Each test starts `rand7()` from its own seed, then calls `rand10()` one or more times. Many different answers are correct. Every answer must be an integer from 1 to 10, and over a long run the ten values must come up evenly.

## Constraints

- One test makes between 1 and 10^5 calls to `rand10()`.
- In a test with 50,000 calls or more, each value must come up within 6% of its fair share, which is one tenth of the calls.
