## Pattern

Binary search on the answer. The best average is hard to find directly, but one guessed average is easy to test in a single walk along running totals.

## Key insight

Take the guess from every number. A run averages at least the guess exactly when what is left of it adds up to zero or more. So each guess becomes a sum question, and its yes or no rules out half of the range of averages.

## Questions that lead there

1. In 2, 6, 1, 5, 9 with k = 3, is the best run three numbers long? Show `question`, and let them try a run of four.
2. How would you be sure to find the best run? Show `every-run`, then step through it. What does each cell cost once you have running totals?
3. How many cells would 10,000 numbers have?
4. Suppose I claim some run averages at least 5. Look at 6, 1, 5, 9. Can you check it without dividing? Show `above-below`, one stage at a time.
5. After you take 5 from every number, which sums tell you the answer is yes? What about a sum of exactly zero?
6. A run ends here. Which earlier total gives it the biggest sum, and which totals are too close to use? Show `test-guess`, then step through the first guess.
7. Step on to the guess of 7. Why does one walk settle it for every run?
8. If no run reaches 7, what do you know about 8? If some run reaches 5, what do you know about 4? Show `close-in`, then step through it.
9. The answer can be a fraction. When is it safe to stop halving?

## Traps

- **Only runs of exactly k.** Ask whether a longer run can beat every run of length k. Let them run `length-k-trap`.
- **A start one place too close.** Ask how many numbers lie between the start total and the end total. Let them run `one-short-trap`.
- **Too few rounds.** Counting rounds from the length of the list stops while the range is still wide. Ask what is being halved. Let them run `example-4`.

## Prerequisites

- Running totals (prefix sums), and getting a run's sum from two of them.
- Keeping the smallest value seen so far in one pass.
- Binary search, at least on a sorted list.
