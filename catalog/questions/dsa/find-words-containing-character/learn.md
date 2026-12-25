## Pattern

Scanning a list once and keeping the index of every item that passes a yes-or-no question.

## Key insight

One match settles a word: once you see the letter, the rest of that word can't change the answer. A no is only certain after the whole word has been read. Every word gets its own answer, so a match never ends the scan of the list.

## Questions that lead there

1. Show `question`. Which indices would you return, and what did you look at to decide?
2. Take `banana` alone. Its first letter is not an a. Can you say no yet?
3. You reach the second letter and it is an a. Do you need the other letters? Why not?
4. Now take `cherry`. How many letters must you read before you can say no?
5. Show `one-word-at-a-time`, then step through it. Before each step, ask which letters will be read.
6. `banana` has three copies of the letter. How many times does its index go in the answer?
7. What do you return if no word has the letter? Does that need any extra code?
8. Show `wrong-checks`. Before each step, ask which word the check will miss.
9. How does the work grow with the words? When does stopping early save nothing?

## Traps

- **Looking only at the first letter.** Ask where the letter can sit in a word. Let them run `first-letter-trap`.
- **Wanting two copies.** Ask whether one copy of the letter is enough. Let them run `repeats-trap`.
- **Stopping at the first matching word.** Ask what happens to the words after it. Let them run `first-match-trap`.
- **Treating position 0 as a miss.** A search that returns a position gives 0 when the word starts with the letter. Ask what `indexOf(x) > 0` says about the word apple. Let them run `single-word-hit`.
- **Adding the index once per copy.** This happens when an inner loop doesn't stop at its first match. Let them run `many-matches`.

## Prerequisites

- Looping over a list and knowing the index of each item.
- Reading a string one letter at a time, or searching it for a letter.
