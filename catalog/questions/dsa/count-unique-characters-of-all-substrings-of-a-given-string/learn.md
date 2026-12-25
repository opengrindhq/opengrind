## Pattern

Contribution counting: don't count the letters in each substring. Count, for each copy of a letter, the substrings where it is alone, and add those up.

## Key insight

A copy is alone in a substring that holds it exactly when the substring starts after the previous copy of that letter and ends before the next one. The starts and ends are free choices, so they multiply. In one pass, a new copy gains the starts after the last copy, and the last copy loses the starts where it was alone.

## Questions that lead there

1. Show `question`. Which letters appear once in the marked substring?
2. How would you get the answer with no cleverness at all? Show `every-substring`, then step through it.
3. What does the second copy of a letter do to the count? What would a third copy do?
4. How many substrings do 100,000 letters have?
5. Show `one-copy`, up to the copy picked. In how many substrings is this A the only A? What stops it on each side?
6. Add the limits. Where can such a substring start, and where can it end? Then show the starts and ends.
7. So how many substrings is that? Now show the block.
8. Reading left to right, you don't know the next copy yet. When the same letter comes again, which substrings gain one, and which lose one? Show `one-pass`, then step through it.
9. Which positions must you remember for each letter? What if there is no earlier copy?

## Traps

- **Ignoring the next copy.** Ask what happens to a substring that runs on past a second copy of the same letter. Let them run `letter-returns`.
- **Counting only letters that are unique in the whole string.** Ask whether a repeated letter can be alone in a smaller piece. Let them run `no-singletons`.
- **Using 0 for a copy that doesn't exist.** Ask how many starts the very first letter has. Let them run `single-letter`.
- **Taking a letter out again at its third copy.** In the plain scan, ask when the letter stopped being unique. Let them run `triple-same`.

## Prerequisites

- What a substring is, and why there are about n²/2 of them.
- Keeping a running total in one pass.
- Multiplying two independent choices.
