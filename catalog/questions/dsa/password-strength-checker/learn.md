## Pattern

Check a list of rules on each item, where any one rule decides. The rules here are a length, three "all characters" checks and a substring search.

## Key insight

An "all" rule is settled by the first character that doesn't fit. So each password needs five separate yes-or-no answers, and one yes makes it weak.

## Questions that lead there

1. Show `question`. Does the label of one password depend on any other password?
2. How many of the five rules must be true for a password to be weak? And for it to be strong?
3. Which rule needs only the length? What does it say about exactly six characters?
4. To decide that a password is not all digits, how many characters do you need to find?
5. When can you stop reading, and when must you read to the end? Show `one-kind`, then step through it.
6. The last row is nearly all uppercase. Why is the answer still no?
7. Which rule is left, and why can't the length or the kinds answer it?
8. Where in the password may a common word start? Show `five-rules`, then step through it.
9. One password there has a capital where the common word has none. Why is it strong?
10. With ten thousand passwords and a hundred common words, which rule does most of the work?

## Traps

- **Counting six as too short.** Ask: "Is six fewer than six?" Let them run `six-mixed-strong`.
- **Using the language's own uppercase check.** Some, like Python's, ignore digits and call a mix of capitals and digits uppercase. Ask what the rule says about every character. Let them run `upper-with-digits`.
- **Asking for all three kinds.** The rules never say a strong password needs a digit, a small letter and a capital. Two kinds are enough. Let them run `upper-with-digits` again.
- **Ignoring case in the word search.** Ask whether a capital and a small letter are the same character. Let them run `word-case`.
- **Looking only at the start of the password.** Ask where else the word could be. Let them run `word-inside`.

## Prerequisites

- Loops over a list and over the characters of a string.
- Joining conditions with "or".
- Finding one string inside another with the language's own method.
