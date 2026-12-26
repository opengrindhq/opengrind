## Pattern

One pass over the word, comparing each letter with the one before it and adding to a running total.

## Key insight

The score is a sum of separate gaps. Each gap depends on two letters side by side and nothing else, so it can be measured once, added and forgotten.

## Questions that lead there

1. Show `question`. In this word, which letters does the score compare?
2. What is the score of a word with only two letters?
3. Add a third letter to that word. Does the first gap change? What is new?
4. How many gaps does a word of seven letters have?
5. So at which letter does the walk start, and why not at the first?
6. What do you need to remember as you move to the next letter?
7. Now show `gaps`, then step through it. At the first step the code goes down. What happens to the total?
8. At the two equal letters, what does the gap add?
9. How do you know, at the end, that no gap was missed?

## Traps

- **Dropping the absolute value.** Ask: "What does your total do when the word goes back towards a?" Let them run `descend-alphabet`.
- **Going round the alphabet.** Ask: "How far is z from a, going by their codes?" Let them run `a-to-z`.
- **Starting at the first letter.** Ask what the loop reads when it looks back from there. Some languages stop with an error. Python reads the last letter of the word and adds a gap that isn't there. Let them run `two-letters-apart`.

## Prerequisites

- Reading a string one letter at a time.
- Characters have numeric codes, and lowercase letters have consecutive ones.
- The absolute value of a difference.
