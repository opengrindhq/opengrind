## Pattern

Find every match in a string, then merge the matched regions so that a run of touching matches is written once.

## Key insight

Once you know which characters are covered, the tags are easy: a bold run starts where a covered character follows an uncovered one, and ends where the next character is uncovered. Overlap and touching stop mattering, because they are just one run.

## Questions that lead there

1. If a word matches at two places, must both places be bold?
2. Suppose two matches touch with no gap. How many pairs of tags should the output have?
3. If you tag each match on its own, what goes wrong where matches meet?
4. Could you decide tags per character instead? What would each character need to know?
5. How do you tell where a run of bold characters starts and where it stops?

## Traps

- **Only the first match.** Ask how many times a word can appear. Let them run `second-match`.
- **Touching parts.** Ask what two parts that end where the next starts should look like. Let them run `adjacent-merge`.
- **A chain of touches.** Ask whether a middle part changes the answer. Let them run `touching-chain`.

## Prerequisites

- Searching for a word at every position in a string.
- Running totals over an array, and using a value that rises and falls as a count.
