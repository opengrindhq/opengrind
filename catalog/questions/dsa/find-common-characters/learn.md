## Pattern

Frequency counting: count the letters of each word, and keep the smallest count seen for each letter.

## Key insight

A letter can be in the answer only as many times as it is in the word with the fewest copies of it. Every other word has at least that many, so one row of smallest counts is the whole answer.

## Questions that lead there

1. Show `question`. Which letters do all three words have?
2. How many `n`'s should the answer have, and which word decides that?
3. How would you pair up the copies by hand? Show `match`, then step through it.
4. Why does the second `n` of the first word find no match? What happens to the other word's `n`?
5. Does it matter where in a word its copies sit? What is the one thing about each letter that matters?
6. After the first word, how many copies of each letter could still be in the answer?
7. The next word has fewer copies of a letter. What changes? What if it has more? Show `fewest`, then step through it.
8. When all the words are read, how do you turn that row into the answer?
9. How much do you store, and does it grow with the number of words?

## Traps

- **Keeping each letter once.** Show the picture named only-once. Ask: "Every word has two of this letter. How many can the answer have?" Let them run `repeated-letters-trap`.
- **Checking only the first and last word.** Ask: "Can a word in the middle rule a letter out?" Let them run `middle-word-trap`.
- **Matching a letter without using up its copy.** Ask: "Which copy does the second one pair with?" Let them run `example-1`.
- **Starting the smallest counts at zero.** Ask: "What is the smaller of zero and any count?" Let them run `one-word`.

## Prerequisites

- Reading a string one letter at a time.
- Turning a letter into its place in the alphabet, from 0 to 25.
