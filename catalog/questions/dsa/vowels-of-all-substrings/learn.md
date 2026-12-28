## Pattern

Contribution counting: don't count the vowels in each substring. Count the substrings that hold each vowel, and add those up.

## Key insight

A substring holds the vowel at position i exactly when it starts at i or before and ends at i or after. That is i + 1 starts and n - i ends, counting from 0. The two choices are free, so they multiply.

## Questions that lead there

1. Show `question`. How many vowels does the marked substring hold? What do we do with that number?
2. How would you get the answer with no cleverness at all? Show `every-substring`, then step through it.
3. How many substrings do 100,000 letters have? Is there time to visit them all?
4. Look back at the filled grid. How many times did we count the u?
5. Show `one-vowel`, up to the vowel picked. Where can a substring that holds this u start? Then show the starts.
6. Where can it end? Then show the ends.
7. So how many substrings hold the u? Now show the block.
8. What are those two numbers for a vowel at position i in a word of n letters?
9. What is left to do for the whole word? Show `one-pass`, then step through it.
10. The whole word holds three vowels, so it is counted three times. Is that a mistake?

## Traps

- **Using i for the number of starts.** Ask how many starts a vowel at the very front has. Let them run `vowel-first`.
- **Using n - i - 1 for the number of ends.** Ask whether a substring can end on the vowel itself. Let them run `vowel-last`.
- **Adding the starts and ends in place of multiplying.** Ask how many ends each start can go with. Let them run `middle-vowel`.
- **Counting equal substrings once.** Ask whether the same letters at two places are one substring or two. Let them run `repeated-vowel`.
- **Keeping the total in a 32-bit integer.** Ask how large the answer gets for a long word of vowels. Let them run `overflow-run`.

## Prerequisites

- What a substring is, and why a word of n letters has about n²/2 of them.
- Keeping a running total in one pass.
- Multiplying two free choices.
