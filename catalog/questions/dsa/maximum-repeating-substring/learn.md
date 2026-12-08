## Pattern

Contiguous substring search through sequential pattern enlargement.

## Key insight

Repeated occurrences must be adjacent without any intermediate characters. Since presence of k repetitions implies presence of all smaller repetitions, searching increasing concatenations until failure guarantees finding the maximum repetition length.

## Questions that lead there

1. What does it mean for a word to be k-repeating versus simply appearing k times?
2. If k repetitions exist as a contiguous substring, does k - 1 repetitions also exist?
3. What is the maximum number of times word could possibly repeat inside sequence?

## Traps

- **Counting total occurrences.** Adding up separated matches rather than consecutive ones fails `separated-occurrences`.
- **Assuming the first occurrence starts the longest run.** Only tracking repetitions from the first match fails `best-run-later`.
- **Mismatch on single characters.** Failing when no copy of word is found fails `single-char-no-match`.

## Prerequisites

- Substring containment operations in strings.
- Monotonicity in prefix substring properties.
