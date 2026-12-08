## Pattern

Fix two things, then scan the string once with a running total that restarts whenever it goes negative. Repeat for every pair.

## Key insight

For two fixed letters, one counts +1 and the other -1. A run whose total has dropped below zero is never worth continuing, because a fresh start is always at least as good. The run only counts when it contains the letter that counts -1.

## Questions that lead there

1. How many substrings does a string of 10,000 letters have? Can you check each one?
2. For one substring, how do you get its variance from its letter counts?
3. If you fix two letters, which one should count up and which one should count down?
4. When the running total falls below zero, what does starting over throw away?
5. What must a run still contain for its total to be a real variance?

## Traps

- **A run of one letter.** Ask: "What does a run of a's say about the gap between two letters?" Let them run `run-without-partner`.
- **A flag that never resets.** Ask: "After the run restarts, which letters are still inside it?" Let them run `stale-b-flag`.
- **Letters that appear once.** Ask what a run with no repeats can be worth. Let them run `alphabet-run`.

## Prerequisites

- Reading a string letter by letter, and counting letters with an array or a map.
- Running totals: the best value of a run that ends at each position.
