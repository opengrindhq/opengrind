## Pattern

Count the values, then count those counts. The answer is a count, so a second round of counting finds it.

## Key insight

Once each value has its count, the question becomes which count appears most often among those counts. On a tie the smaller count wins, so scan the counts in increasing order and only replace the winner when the tally is strictly bigger.

## Questions that lead there

1. For each value in the list, how many times does it appear?
2. After that, what kind of numbers do you have, and what is the question asking about them?
3. Which count appears most often among those numbers?
4. When two counts tie, which one does the statement choose?
5. How would you find the count that wins without comparing every pair?

## Traps

- **Returning the biggest count.** Ask whether the answer must be a count some single value has. Let them run `largest-trap`.
- **Breaking ties toward the larger count.** Ask which count the statement picks on a tie. Let them run `two-way-tie`.
- **Returning the most common value.** Ask whether the answer is a value from the list or a count. Let them run `typical`.

## Prerequisites

- Counting how often each item appears in a list.
- Scanning a set of counts once and keeping the best seen so far.
