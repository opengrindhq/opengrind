## Pattern

Interval dynamic programming with a budget: an answer for every stretch of the string at every budget, filled so that each stretch comes after the shorter ones inside it.

## Key insight

A palindrome in a stretch either pairs the two end letters or leaves one of them out. Leaving one out costs nothing, so the shorter stretch keeps the whole budget. Pairing them costs the shorter way around the alphabet, adds 2, and hands the rest of the budget to the stretch between them.

## Questions that lead there

1. Show `question`. If you keep some letters, which ones must end up equal for a palindrome?
2. How many moves make two letters equal? What about a and z?
3. Show `every-choice`, then step through it. At each step, ask what the pair costs and whether the budget covers it.
4. How many choices are there for 200 letters?
5. Look only at the first and last letter. Either both are used, or one is left out. What is left to solve in each case?
6. If the ends are paired, how much budget does the stretch between them get? And if one end is skipped?
7. So what two things must one cell of a table be about?
8. Show `budgets`, then step through it. Before each step, ask what the ends cost, which budgets can pay, and which blue cell each green one will read.
9. At the step where the ends cost more than the budget, where do the values come from?
10. Which cell is the answer?

## Traps

- **Measuring the alphabet in a straight line.** Ask how many moves take a to z. Let them run `a-to-z-wraps`.
- **Adding 2 without paying for the pair.** Ask how much budget the stretch between the ends has left. Let them run `repeated-with-gap`.
- **Always pairing the ends when the budget allows it.** Ask whether that move could do more good elsewhere. Let them run `pair-wastes-budget`.
- **Counting 1 for the empty stretch between two neighbours.** Ask how many letters are between them. Let them run `same-letter-run`.

## Prerequisites

- Strings and subsequences, and what makes a palindrome.
- Filling a table from smaller cases to larger ones.
- The same question without a budget, the longest palindromic subsequence, helps but isn't needed.
