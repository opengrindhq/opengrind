## Pattern

Split one input into two parts and compare a count taken from each part.

## Key insight

Only the number of vowels on each side matters. Each vowel adds one to the count for its half, and the answer is whether the two counts are equal. Two counters and one pass are enough.

## Questions that lead there

1. Which letters are counted, and do capital letters count?
2. For a letter near the middle, which half does it belong to?
3. Do you need to know which vowels they are, or only how many?
4. At the end, what do you compare, and what makes the halves alike?

## Traps

- **Counting only lowercase vowels.** Ask whether `A` and `I` are vowels in the statement. Let them run `upper-vowels`.
- **Cutting the string one letter early.** Ask which half the letter just before the middle belongs to. Let them run `split-matters`.
- **Comparing the wrong things.** Ask whether the halves must have the same letters or the same number of vowels. Let them run `all-vowels`.

## Prerequisites

- Reading a string by position.
- Keeping a count and comparing two counts.
